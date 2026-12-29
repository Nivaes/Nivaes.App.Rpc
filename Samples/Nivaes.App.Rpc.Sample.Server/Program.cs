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

        builder.Services.AddHealthChecks();

        builder.RpcService()
            .AddMongoRpcService(repositoryName: nameof(Repositories.DbAppMongo), mongoConnectionName: "DbAppMongo")
            .AddEfcRpcService<ServerDatabaseContext>(repositoryName: nameof(Repositories.DbAppPossgreSql))
            .AddPostgreDocumentRpcService(
                repositoryName: nameof(Repositories.DbAppPossgreDocument),
                connectionStringName: "DbAppSample",
                configureStoreOptions: options =>
                {
                    options.DatabaseSchemaName = "Documentss";
                    options.DocumentName<UserDataModel>("userss");
                    options.DocumentName<ProductDataModel>("products");
                    options.DocumentName<OrderDataModel>("orders");
                    options.DocumentName<AddressDataModel>("addresses");
                    options.DocumentName<CategoryDataModel>("categories");
                    options.DocumentName<InventoryDataModel>("inventories");
                });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.InitializeRpcServer();

        SerializerModel.Register<UserDataModel>();
        SerializerModel.Register<ProductDataModel>();
        SerializerModel.Register<OrderDataModel>();
        SerializerModel.Register<AddressDataModel>();
        SerializerModel.Register<CategoryDataModel>();
        SerializerModel.Register<InventoryDataModel>();

        app.MapDefaultEndpoints();

        await app.RunAsync();
    }
}