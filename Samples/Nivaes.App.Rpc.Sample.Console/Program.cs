using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.App.Rpc.Sample.Client;
using Nivaes.App.Rpc.Sample.Client.LiteDB;
using Nivaes.DataTestGenerator;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample;

internal static class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Logging.SetMinimumLevel(LogLevel.Debug);
        builder.Logging.AddFilter("Microsoft", LogLevel.Information);
        builder.Logging.AddFilter("Nivaes", LogLevel.Trace);

        var url = builder.Configuration["services:RpcSampleSerice:Grpc:0"];
        var sqliteDatabasePath = "sqliteclient.db";
        var liteDatabasePath = "litedbclient.db";

        builder.AddRpcClient<ClientDatabaseContext>(new Uri(url!), repositoryName: nameof(Repositories.DbAppSqlite), idTenant: 100, idClient: 1, 
            (sp, optionAction) =>
            {
                optionAction.UseSqlite($"Data Source={sqliteDatabasePath}");
            });

        //builder.AddRpcClient<ClientLiteDatabaseContext>(new Uri(url!), repositoryName: nameof(Repositories.DbAppMongo), idTenant: 100, idClient: 1, 
        //    (sp) =>
        //    {
        //        //optionAction.UseLiteDB($"Data Source={liteDatabasePath}");
        //    });

        SerializerModel.Register<UserDataModel>();

        using var host = builder.Build();

        await host.Services.InitializeRpcClientAsync();

        await host.StartAsync();

        await Task.Delay(1000);

        try
        {
            await ClientDatabaseStart.InitializeDatabase(host);

            await SaveUsers(host);

            await Task.Delay(600);
        }
        finally
        {
            await host.StopAsync();
        }
    }

    private static async Task SaveUsers(IHost host)
    {
        var factory = host.Services.GetService<IDbContextFactory<ClientDatabaseContext>>();

        await using var db = await factory!.CreateDbContextAsync();

        var users = new List<UserDataModel>();

        for (int i = 1; i <= 10; i++)
        {
            var contact = ContactGenerator.GenerateContact();

            var user = new UserDataModel
            {
                IdUser = Guid.NewGuid(),
                Identification = $"ID{i:00000}",
                Name = contact.SortName,
                GivenName = contact.GivenName,
                FamilyName = contact.FamilyName,
                Email = contact.Email,
                PhoneNumber = contact.TelephoneNumber
            };

            users.Add(user);
        }

        await db.Users.AddRangeAsync(users);
        await db.SaveChangesAsync();
    }
}