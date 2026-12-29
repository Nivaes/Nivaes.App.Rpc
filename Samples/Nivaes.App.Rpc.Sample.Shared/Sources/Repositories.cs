namespace Nivaes.App.Rpc.Sample
{
    public enum Repositories
    {
        // Use mongodb
        DbAppMongo = 1,

        // Use Postgre with entity framework.
        DbAppPostgreSql = 2,

        // Use Marted for PostgreSql documentes.
        DbAppMarted = 3,
    }
}
