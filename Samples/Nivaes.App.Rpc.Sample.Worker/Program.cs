using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.App.Rpc.Sample;
using Nivaes.App.Rpc.Sample.Client;
using Nivaes.App.Rpc.Sample.Worker;
using Nivaes.Serializer;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.SetMinimumLevel(LogLevel.Debug);
builder.Logging.AddFilter("Microsoft", LogLevel.Information);
builder.Logging.AddFilter("Nivaes", LogLevel.Trace);

var url = builder.Configuration["services:RpcSampleSerice:Grpc:0"];
var databasePath = "client.db";

builder.AddRpcClient<ClientDatabaseContext>(new Uri(url!), repositoryName: "DbAppMongo", idTenant: 100, idClient: 4, (sp, optionAction) =>
{
    optionAction.UseSqlite($"Data Source={databasePath}");
});

builder.Services.AddHostedService<Worker>();

SerializerModel.Register<UserDataModel>();
//Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions.RegisterRpcDataModelsActions();

builder.AddServiceDefaults();

var host = builder.Build();

await host.Services.InitializeRpcClientAsync();

await ClientDatabaseStart.InitializeDatabase(host);

await host.RunAsync();

