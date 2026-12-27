using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.Sample.Client;
using Nivaes.App.Rpc.Sample.Client.LiteDB;

namespace Nivaes.App.Rpc.Sample;

public static class CreateDocumentDatas
{
    public static async Task InitializeCreateDatas(IHost host)
    {
        await CreateSampleData(host);
    }
    private static async Task CreateSampleData(IHost host)
    {
        var liteDatabase = host.Services.GetService<ClientLiteDatabaseContext>();
    }
}
