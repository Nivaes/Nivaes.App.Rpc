var builder = DistributedApplication.CreateBuilder(args);

#region Database
var postgres = builder.AddPostgres("RpcPostgres", port: 5432)
                      .WithLifetime(ContainerLifetime.Session)
                      .WithDataVolume()
                      .WithPgAdmin()
                      .WithPgWeb();

var serverDb = postgres.AddDatabase("DbAppSample");

var dbMongo = builder.AddMongoDB("RpcMongoDB")
                .WithLifetime(ContainerLifetime.Session)
                .WithDataVolume()
                .WithMongoExpress()
                .WithDbGate();
var mongoDb = dbMongo.AddDatabase("DbAppMongo");
#endregion

#region Server
var appWebApi = builder.AddDotnetProject(
                    "RpcSampleSerice",
                    Path.Combine("..", "..", "..", "Samples", "Nivaes.App.Rpc.Sample.Server", "Nivaes.App.Rpc.Sample.Server.csproj"))
                .WithHttpsEndpoint(name: "grpc")
                .WithHttpHealthCheck("/health")
                .WithReference(serverDb)
                .WaitFor(serverDb)
                .WithReference(mongoDb)
                .WaitFor(mongoDb);

var serverDbMigrations = appWebApi
                .AddEFMigrations("RpcSampleServerDbMigrations", "Nivaes.App.Rpc.Sample.Server.ServerDatabaseContext")
                .WithReference(serverDb)
                .WaitFor(serverDb)
                .RunDatabaseUpdateOnStart();

appWebApi.WaitForCompletion(serverDbMigrations);
#endregion

#region Clients
builder.AddDotnetProject(
                    "RpcSampleConsole",
                    Path.Combine("..", "..", "..", "Samples", "Nivaes.App.Rpc.Sample.Console", "Nivaes.App.Rpc.Sample.Console.csproj"))
                .WithReference(appWebApi)
                .WaitFor(appWebApi);

//builder.AddDotnetProject(
//                    "RpcSampleConsoleRead",
//                    Path.Combine("..", "..", "..", "Samples", "Nivaes.App.Rpc.Sample.Console.Read", "Nivaes.App.Rpc.Sample.Console.Reader.csproj"))
//                .WithReference(appWebApi)
//                .WaitFor(appWebApi);

//builder.AddDotnetProject(
//                    "RpcSampleConsoleWriter",
//                    Path.Combine("..", "..", "..", "Samples", "Nivaes.App.Rpc.Sample.Console.Writer", "Nivaes.App.Rpc.Sample.Console.Writer.csproj"))
//                .WithReference(appWebApi)
//                .WaitFor(appWebApi);

//builder.AddDotnetProject(
//                    "RpcSampleConsoleWorker",
//                    Path.Combine("..", "..", "..", "Samples", "Nivaes.App.Rpc.Sample.Worker", "Nivaes.App.Rpc.Sample.Worker.csproj"))
//                .WithReference(appWebApi)
//                .WaitFor(appWebApi);
#endregion

builder.Build().Run();
