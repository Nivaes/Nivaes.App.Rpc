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
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
        builder.Logging.AddFilter("Nivaes", LogLevel.Trace);

        var url = builder.Configuration["services:RpcSampleSerice:Grpc:0"];
        var sqliteDatabasePath = "sqliteclient.db";
        var liteMartenDatabasePath = "litedmarten.db";
        var liteMongoDatabasePath = "litedmongo.db";

        builder.AddRpcClient<ClientDatabaseContext>(
            (sp, options) => options
                .UseUrl(new Uri(url!))
                .UseRepository(nameof(Repositories.DbAppPostgreSql))
                .UseTenant(100)
                .UseClient(1)
                .UseCache("synccach.db"),
            (sp, optionAction) =>
            {
                optionAction.UseSqlite($"Data Source={sqliteDatabasePath}");
            });

        builder.AddRpcClient<ClientMartenLiteDatabaseContext>(
            (sp, options) => options
                .UseUrl(new Uri(url!))
                .UseRepository(nameof(Repositories.DbAppMarted))
                .UseTenant(100)
                .UseClient(1),
            (sp, optionAction) =>
            {
                optionAction.UseLiteDB($"Filename={liteMartenDatabasePath}");
            });

        builder.AddRpcClient<ClientMongoLiteDatabaseContext>(
            (sp, options) => options
                .UseUrl(new Uri(url!))
                .UseRepository(nameof(Repositories.DbAppMongo))
                .UseTenant(100)
                .UseClient(1),
            (sp, optionAction) =>
            {
                optionAction.UseLiteDB($"Filename={liteMongoDatabasePath}");
            });

        SerializerModel.Register<UserDataModel>();
        SerializerModel.Register<ProductDataModel>();
        SerializerModel.Register<OrderDataModel>();
        SerializerModel.Register<AddressDataModel>();
        SerializerModel.Register<CategoryDataModel>();
        SerializerModel.Register<InventoryDataModel>();

        using var host = builder.Build();

        await host.Services.InitializeRpcClientAsync();

        await host.StartAsync();

        await Task.Delay(1000);

        try
        {
            await ClientDatabaseStart.InitializeDatabase(host);

            Task.WaitAll(
                CreateEntityFrameworkDatas.InitializeCreateDatas(host),
                CreateMartenDatas.InitializeCreateDatas(host),
                CreateMongoDatas.InitializeCreateDatas(host)
             );

            await Task.Delay(600);
        }
        finally
        {
            await host.StopAsync();
        }
    }

    
}