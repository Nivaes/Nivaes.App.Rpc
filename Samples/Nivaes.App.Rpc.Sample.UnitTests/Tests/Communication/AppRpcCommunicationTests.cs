using System.Net;
using Aspire.Hosting.ApplicationModel;
using AutoFixture.Xunit3;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Testing.Platform.Services;
using Nivaes.App.Rpc.Sample;
using Nivaes.App.Rpc.Protocol;
using Nivaes.DataTestGenerator;
using Nivaes.Serializer;
using Google.Protobuf;

namespace Nivaes.App.Rpc.Sample.Tests
{
    [Collection(nameof(AppApiRpcHostFixture))]
    public class AppRpcCommunicationTests
    {
        private readonly AppApiRpcHostFixture fixture;
        private readonly ITestOutputHelper output;

        public AppRpcCommunicationTests(AppApiRpcHostFixture fixture, ITestOutputHelper output)
        {
            this.fixture = fixture;
            this.output = output;

            SerializerModel.Register<UserDataModel>();
        }

        [Fact]
        public async Task ApiRpcService_Test()
        {
            var ct = CancellationToken.None;

            using var httpClient = fixture.GetHttpClient();

            using (var response = await httpClient.GetAsync("/health", ct))
            {
                response.IsSuccessStatusCode.ShouldBeTrue();
                response.StatusCode.ShouldBe(HttpStatusCode.OK);
            }
        }

        [Theory, AutoData()]
        public async Task ApiRpc_Communication_Echo_Test(string message)
        {
            var ct = CancellationToken.None;

            var echoService = fixture.CreateRpcEchoService();

            var messageEcho = await echoService.EchoAsync(new EchoRequest { Message = message });

            messageEcho.Message.ShouldBe(message);
        }
         
        [Fact]
        public async Task ApiRpc_Communication_SyncData_Test()
        {
            var syncDataService = fixture.CreateSyncDataService();

            async IAsyncEnumerable<SyncData> GetUsers()
            {
                var contact = ContactGenerator.GenerateContact();

                int i = 1;
                var item = new UserDataModel
                {
                    IdUser = Guid.NewGuid(),
                    Identification = $"ID{i:00000}",
                    Name = contact.SortName,
                    GivenName = contact.GivenName,
                    FamilyName = contact.FamilyName,
                    Email = contact.Email,
                    PhoneNumber = contact.TelephoneNumber,
                    DateTimeStamp = DateTime.UtcNow
                };
                var idType = SerializerModel.GetIdClass(item.GetType());
                var itemData = SerializerModel.Serialize(idType, item).ToArray();

                yield return new SyncData
                {
                    Id = item.Id.ToString("D"),
                    Data = ByteString.CopyFrom(itemData),
                    EntityType = idType,
                    TimeStampTicks = DateTime.UtcNow.Ticks
                };
            }
            var items = GetUsers();

            await syncDataService.SendData(items, "DbAppMongo".RepositoryHash(), 10, 1, fixture.CancellationToken);

            var requestGet = new SyncDataRequest
            {
                IdRepository = "DbAppMongo".RepositoryHash(),
                IdTenant = 10,
                IdClient = 1,
                LastTimestampTicks = DateTime.UtcNow.Ticks
            };

            var itemsCopy = syncDataService.GetData(requestGet, fixture.CancellationToken);

            var syncDataCopy = await itemsCopy.FirstOrDefaultAsync();
            syncDataCopy.ShouldNotBeNull();

            var itemData = SerializerModel.Deserialize(syncDataCopy.EntityType, syncDataCopy.Data.Span);

            itemData.ShouldNotBeNull();
        }

        [Fact]
        public async Task ApiRpc_Communication_Connection_SyncData_Test()
        {
            var syncDataService = fixture.CreateSyncDataService();

            var connectionTask = Task.Run(async() =>
            {
                var requestSend = new SyncConnectionRequest
                {
                    IdRepository = "DbAppMongo".RepositoryHash(),
                    IdClient = 1
                };
                var connection = syncDataService.Connect(requestSend, fixture.CancellationToken);

                await foreach (var item in connection)
                {
                    item.ShouldNotBeNull();

                    var itemData = SerializerModel.Deserialize(item.EntityType, item.Data.Span);

                    itemData.ShouldNotBeNull();
                    var user = (UserDataModel)itemData;

                    user.ShouldNotBeNull();
                    user.Name.ShouldNotBeNull();
                    output.WriteLine($"{user.Identification}:{user.Name}");
                }
            });
            await Task.Delay(50);

            async IAsyncEnumerable<SyncData> GetUsers()
            {
                for (int i = 1; i <= 10; i++)
                {
                    var contact = ContactGenerator.GenerateContact();

                    var item = new UserDataModel
                    {
                        IdUser = Guid.NewGuid(),
                        Identification = $"ID{i:00000}",
                        Name = contact.SortName,
                        GivenName = contact.GivenName,
                        FamilyName = contact.FamilyName,
                        Email = contact.Email,
                        PhoneNumber = contact.TelephoneNumber,
                        DateTimeStamp = DateTime.UtcNow
                    };

                    var idType = SerializerModel.GetIdClass(item.GetType());
                    var itemData = SerializerModel.Serialize(item.GetType(), item);

                    yield return new SyncData
                    {
                        Id = item.Id.ToString("D"),
                        Data = ByteString.CopyFrom(itemData),
                        EntityType = idType,
                        TimeStampTicks = DateTime.UtcNow.Ticks
                    };
                }
            }
            var items = GetUsers();

            try
            {
                await syncDataService.SendData(items, "DbAppMongo".RepositoryHash(), 12, 1, fixture.CancellationToken);
            }
            catch (RpcException ex)
            {
                output.WriteLine($"gRPC: {ex.StatusCode}: {ex.Status.Detail}");

                var loggerService = fixture.App!.Services
                    .GetRequiredService<ResourceLoggerService>();

                await foreach (var batch in loggerService.GetAllAsync("RpcSampleSerice"))
                {
                    foreach (var line in batch)
                        output.WriteLine(line.Content);
                }

                throw;
            }
        }
    
        [Fact]
        public async Task ApiRpc_Communication_Multi_Connection_SyncData_Test()
        {
            var syncDataService = fixture.CreateSyncDataService();

            async Task Connection(uint i)
            {
                var requestSend = new SyncConnectionRequest
                {
                    IdRepository = "DbAppMongo".RepositoryHash(),
                    IdClient = i
                };
                var connection = syncDataService.Connect(requestSend, fixture.CancellationToken);

                try
                {
                    await foreach (var item in connection
                            .WithCancellation(fixture.CancellationToken))
                    {
                        item.ShouldNotBeNull();

                        var itemData = SerializerModel.Deserialize(item.EntityType, item.Data.Span);

                        itemData.ShouldNotBeNull();
                        var user = (UserDataModel)itemData;

                        user.ShouldNotBeNull();
                        user.Name.ShouldNotBeNull();

                        output.WriteLine($"{i} - {user.Identification}:{user.Name}");
                    }
                }
                catch (Exception ex)
                {
                    output.WriteLine(ex.ToString());
                }
            }
            
            var taskConnection1 = Task.Run(async () => await Connection(1));
            var taskConnection2 = Task.Run(async () => await Connection(2));
            var taskConnection3 = Task.Run(async () => await Connection(3));
            var taskConnection4 = Task.Run(async () => await Connection(4));

            await Task.Delay(5000);

            async IAsyncEnumerable<SyncData> GetUsers()
            {
                for (int i = 1; i <= 3; i++)
                {
                    var contact = ContactGenerator.GenerateContact();

                    var item = new UserDataModel
                    {
                        IdUser = Guid.NewGuid(),
                        Identification = $"ID{i:00000}",
                        Name = contact.SortName,
                        GivenName = contact.GivenName,
                        FamilyName = contact.FamilyName,
                        Email = contact.Email,
                        PhoneNumber = contact.TelephoneNumber,
                        DateTimeStamp = DateTime.UtcNow
                    };
                    var idClass = SerializerModel.GetIdClass(item.GetType());
                    var itemData = SerializerModel.Serialize(idClass, item).ToArray();

                    yield return new SyncData
                    {
                        Id = item.Id.ToString("D"),
                        Data = ByteString.CopyFrom(itemData),
                        EntityType = idClass,
                        TimeStampTicks = DateTime.UtcNow.Ticks
                    };
                }
            }
            var items = GetUsers();
            await syncDataService.SendData(items, "DbAppMongo".RepositoryHash(), 13, 1, fixture.CancellationToken);
        }
    }
}
