using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.AspNetCore;
using Nivaes.App.Rpc.AspNetCore.Hosting;
using Nivaes.App.Rpc.AspNetCore.MongoDB;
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
            .AddMongoRpcService(
                repositoryName: nameof(Repositories.DbAppMongo),
                mongoConnectionName: "DbAppMongo",
                configureStoreOptions: options =>
                {
                    options.CollectionName<UserDataModel>("users");
                    options.CollectionName<ProductDataModel>("products");
                    options.CollectionName<OrderDataModel>("orders");
                    options.CollectionName<AddressDataModel>("addresses");
                    options.CollectionName<CategoryDataModel>("categories");
                    options.CollectionName<InventoryDataModel>("inventories");
                })
            .AddEfcRpcService<ServerDatabaseContext>(repositoryName: nameof(Repositories.DbAppPostgreSql))
            .AddMartenRpcService(
                repositoryName: nameof(Repositories.DbAppMarted),
                connectionStringName: "DbAppSample",
                configureStoreOptions: options =>
                {
                    options.DatabaseSchemaName = "Documentss";
                    options.Schema.For<UserDataModel>().DocumentAlias("userss");
                    options.Schema.For<ProductDataModel>().DocumentAlias("products");
                    options.Schema.For<OrderDataModel>().DocumentAlias("orders");
                    options.Schema.For<AddressDataModel>().DocumentAlias("addresses");
                    options.Schema.For<CategoryDataModel>().DocumentAlias("categories");
                    options.Schema.For<InventoryDataModel>().DocumentAlias("inventories");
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