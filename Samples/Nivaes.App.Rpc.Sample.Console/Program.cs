using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.App.Rpc.Sample.Client;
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
        var databasePath = "client.db";

        builder.AddRpcClient<DatabaseContext>(new Uri(url!), repositoryName: "DbAppMongo", idTenant: 100, idClient: 1, (sp, optionAction) =>
        {
            optionAction.UseSqlite($"Data Source={databasePath}");
        });

        SerializerModel.Register<UserDataModel>();
        //Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions.RegisterRpcDataModelsActions();

        using var host = builder.Build();

        await host.Services.InitializeRpcClientAsync();

        await host.StartAsync();

        await Task.Delay(1000);

        try
        {
            await DatabaseStart.InitializeDatabase(host);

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
        //await using DatabaseContext db = new DatabaseContext();
        var factory = host.Services.GetService<IDbContextFactory<DatabaseContext>>();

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