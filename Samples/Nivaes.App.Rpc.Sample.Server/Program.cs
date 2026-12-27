using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.AspNetCore;
using Nivaes.App.Rpc.AspNetCore.Hosting;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample.Server;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddServiceDefaults();

        builder.AddNpgsqlDbContext<ServerDatabaseContext>(
            "DbAppSample",
            configureDbContextOptions: options => options.UseNpgsql(npgsql => npgsql.EnableRetryOnFailure()));

        //builder.AddMongoDBClient(connectionName: "DbAppMongo");

        // Add services to the container.
        //builder.Services.AddGrpc();
        builder.Services.AddHealthChecks();

        builder.RpcService()
            .AddMongoRpcService(repositoryName: nameof(Repositories.DbAppMongo), mongoConnectionName: "DbAppMongo")
            .AddEfcRpcService<ServerDatabaseContext>(repositoryName: nameof(Repositories.DbAppPossgreSql))
            .AddPostgreDocumentRpcService(repositoryName: nameof(Repositories.DbAppPossgreDocument));

        //Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions.RegisterRpcDataModelsActions();
        //RpcDataModelTypeContainerHelper.RegisterRpcDataModels([
        //    RpcDataModelTypeContainerHelper.New<UserDataModel>()
        //]);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.InitializeRpcServer();

        SerializerModel.Register<UserDataModel>();
        SerializerModel.Register<ProductDataModel>();
        SerializerModel.Register<OrderDataModel>();
        SerializerModel.Register<AddressDataModel>();
        SerializerModel.Register<CategoryDataModel>();
        SerializerModel.Register<InventoryDataModel>();

        //app.UseRouting();
        //app.UseEndpoints(endpoints =>
        //{
        //    endpoints.MapGrpcService<SendSyncDataService>();
        //});

        //app.MapGet("/test", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
        //app.MapGet("/test", () => "OK");

        app.MapDefaultEndpoints();

        await app.RunAsync();
    }
}