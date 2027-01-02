using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.App.Rpc.Sample;
using Nivaes.App.Rpc.Sample.Client;
using Nivaes.App.Rpc.Sample.Worker;
using Nivaes.Serializer;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.SetMinimumLevel(LogLevel.Debug);
builder.Logging.AddFilter("Microsoft", LogLevel.Information);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
builder.Logging.AddFilter("Nivaes", LogLevel.Trace);

var url = builder.Configuration["services:RpcSampleSerice:Grpc:0"];
var sqliteDatabasePath = "sqliteclient.db";

builder.AddRpcClient<ClientDatabaseContext>(
    (sp, options) => options
        .UseUrl(new Uri(url!))
        .UseRepository(nameof(Repositories.DbAppPostgreSql))
        .UseTenant(100)
        .UseClient(4)
        .UseCache("synccach.db"),
    (sp, optionAction) =>
{
    optionAction.UseSqlite($"Data Source={sqliteDatabasePath}");
});

builder.Services.AddHostedService<Worker>();

SerializerModel.Register<UserDataModel>();
SerializerModel.Register<ProductDataModel>();
SerializerModel.Register<OrderDataModel>();
SerializerModel.Register<AddressDataModel>();
SerializerModel.Register<CategoryDataModel>();
SerializerModel.Register<InventoryDataModel>();
//Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions.RegisterRpcDataModelsActions();

builder.AddServiceDefaults();

var host = builder.Build();

await host.Services.InitializeRpcClientAsync();

await ClientDatabaseStart.InitializeDatabase(host);

await host.RunAsync();

