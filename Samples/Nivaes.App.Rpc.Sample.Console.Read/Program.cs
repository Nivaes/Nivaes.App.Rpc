using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.App.Rpc.Sample.Client;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample.Reader;

internal static class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Logging.SetMinimumLevel(LogLevel.Debug);
        builder.Logging.AddFilter("Microsoft", LogLevel.Information);
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
        builder.Logging.AddFilter("Nivaes", LogLevel.Trace);
        builder.Logging.AddConsole();

        var url = builder.Configuration["services:RpcSampleSerice:Grpc:0"];
        var sqliteDatabasePath = "sqliteclient.db";

        builder.AddRpcClient<ClientDatabaseContext>(
            (sp, options) => options
                .UseUrl(new Uri(url!))
                .UseRepository(nameof(Repositories.DbAppPostgreSql))
                .UseTenant(100)
                .UseClient(2)
                .UseCache("synccach.db"),
            (sp, optionAction) =>
        {
            optionAction.UseSqlite($"Data Source={sqliteDatabasePath}");
        });

        SerializerModel.Register<UserDataModel>();
        SerializerModel.Register<ProductDataModel>();
        SerializerModel.Register<OrderDataModel>();
        SerializerModel.Register<AddressDataModel>();
        SerializerModel.Register<CategoryDataModel>();
        SerializerModel.Register<InventoryDataModel>();

        //Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions.RegisterRpcDataModelsActions();

        using var host = builder.Build();

        await host.Services.InitializeRpcClientAsync();

        await host.StartAsync();

        await Task.Delay(1000);

        try
        {
            await ClientDatabaseStart.InitializeDatabase(host);

            await Task.Delay(6000);
        }
        finally
        {
            await host.StopAsync();
        }
    }
}