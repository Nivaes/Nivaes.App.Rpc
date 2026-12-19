//using System.Runtime.CompilerServices;
//using Grpc.Core;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Nivaes.Serializer;

//namespace Nivaes.App.Rpc.Client.Sqlite;

//internal class RpcSyncDataWorker<TContext>(
//        SyncClientConfiguration clientConfiguration,
//        IDbContextFactory<TContext> dbFactory,
//        IDbContextFactory<RpcSyncDatabaseContext> syncDbFactory,
//        ISyncDataService syncDataService,
//        RpcSyncDataSignal signal,
//        ILogger<RpcSyncDataWorker<TContext>> logger)
//    : BackgroundService
//    where TContext : DbContext
//{
//    /// <summary>
//    /// Execute the backgroud service.
//    /// </summary>
//    /// <param name="cancellationToken">Cancellation token.</param>
//    /// <returns>Task.</returns>
//    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
//    {
//        logger.LogDebug("Rpc RpcSyncDataWorker.ExecuteAsync");

//        var waitTask = signal.WaitAsync(cancellationToken).AsTask();
//        var delayTask = Task.Delay(TimeSpan.FromMinutes(30), cancellationToken);

//        await ReadDatas(cancellationToken);

//        _ = Task.Run(() => ReceiverDatas(cancellationToken));

//        while (!cancellationToken.IsCancellationRequested)
//        {
//            try
//            {
//                var completed = await Task.WhenAny(waitTask, delayTask);

//                await ProcessAsync(cancellationToken);
//            }
//            catch (Exception ex)
//            {
//                logger.LogError(ex, "Sync RPC error");
//            }

//            try
//            {
//                await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
//            }
//            catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
//            {
//                logger.LogDebug("Rpc Cancelation RpcSyncDataWorker.ExecuteAsync");

//                return;
//            }
//        }

//        logger.LogDebug("Rpc RpcSyncDataWorker.ExecuteAsync<----------------------------Fin----------------->");
//    }

//    /// <summary>
//    /// Process the backgroud service.
//    /// Get data of buffer and send to web service.
//    /// </summary>
//    /// <param name = "cancellationToken" > Cancellation token.</param>
//    /// <returns>Task.</returns>
//    private async Task ProcessAsync(CancellationToken cancellationToken)
//    {
//        logger.LogDebug("Rpc RpcSyncDataWorker.ProcessAsync");

//        try
//        {
//            await UpdateLastTimestampSetting(cancellationToken);

//            var syncDatas = SyncGetDatas(cancellationToken);

//            await syncDataService.SendData(
//                syncDatas,
//                clientConfiguration.IdRepository,
//                clientConfiguration.IdTenant,
//                clientConfiguration.IdClient,
//                cancellationToken);
//        }
//        catch (Exception ex)
//        {
//            logger.LogWarning(ex, "Unable to sync data");
//        }
//    }

//    /// <summary>
//    /// Get data for buffer database.
//    /// </summary>
//    /// <param name="cancellationToken">Cancelotion token.</param>
//    /// <returns>Enumeble with data of server.</returns>
//    private async IAsyncEnumerable<SyncData> SyncGetDatas([EnumeratorCancellation] CancellationToken cancellationToken)
//    {
//        logger.LogDebug("Rpc RpcSyncDataWorker.SyncGetDatas");

//        await using var db = await syncDbFactory.CreateDbContextAsync(cancellationToken);

//        var items = db.SyncDatas
//            .OrderBy(x => x.TimeStampTicks)
//            //.Take(50)
//            .AsAsyncEnumerable();

//        await foreach (var item in items)
//        {
//            logger.LogTrace($"Rpc Send item: {item.Id} . {item.EntityType}");

//            yield return item;

//            db.Remove(item);
//        }

//        await db.SaveChangesAsync(cancellationToken);
//    }

//    /// <summary>
//    /// Read datas of web service and write in database.
//    /// </summary>
//    /// <param name="cancellationToken">Cancellation Token.</param>
//    /// <returns>Task.</returns>
//    private async Task ReadDatas(CancellationToken cancellationToken)
//    {
//        logger.LogDebug("Rpc RpcSyncDataWorker.ReadDatas.");

//        var rquest = new SyncDataRequest
//        {
//            IdRepository = clientConfiguration.IdRepository,
//            IdTenant = clientConfiguration.IdTenant,
//            IdClient = clientConfiguration.IdClient,
//            LastTimestampTicks = await LastTimestampSetting(cancellationToken) - TimeSpan.FromMinutes(5).Ticks
//        };

//        var items = syncDataService.GetData(rquest, cancellationToken);

//        try
//        {
//            await SaveDatas(items, cancellationToken);

//            await UpdateLastTimestampSetting(cancellationToken);
//        }
//        catch (Exception ex)
//        {
//            logger.LogError(ex, "RPC read datas error.");
//        }
//    }

//    /// <summary>
//    /// Receiver datas of dateservices and write in database.
//    /// </summary>
//    /// <param name="cancellationToken"></param>
//    /// <returns></returns>
//    private async Task ReceiverDatas(CancellationToken cancellationToken)
//    {
//        logger.LogDebug("Rpc RpcSyncDataWorker.ReceiverDatas.");
//        var requestSend = new SyncConnectionRequest
//        {
//            IdRepository = clientConfiguration.IdRepository,
//            IdTenant = clientConfiguration.IdTenant,
//            IdClient = clientConfiguration.IdClient,
//        };

//        var connection = syncDataService.Connect(requestSend, cancellationToken);

//        try
//        {
//            await SaveDatas(connection, cancellationToken);
//        }
//        catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
//        {
//            logger.LogDebug("Rpc connection cancelled");
//        }
//        catch (Exception ex)
//        {
//            logger.LogError(ex, "RPC receiver datas error.");
//        }
//    }

//    private async Task SaveDatas(IAsyncEnumerable<SyncData> items, CancellationToken cancellationToken)
//    {
//        logger.LogDebug("Rpc RpcSyncDataWorker.SaveDatas.");

//        await foreach (var item in items.WithCancellation(cancellationToken))
//        {
//            logger.LogTrace($"RPC receiving item: {item.Id} . {item.EntityType}");

//            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

//            //if (!Singleton<RpcDataModelsTypeContainer>.Instance.RpcDataModelsType.TryGetValue(item.EntityType, out var syncDataType))
//            //{
//            //    logger.LogError($"The type {item.EntityType} not register.");
//            //    continue;
//            //}

//            var dataItem = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span);

//            await db.UpdateItemAsync(dataItem!);

//            using (RpcSyncDataInterceptorScope.Suppress(db.ContextId))
//            {
//                await db.SaveChangesAsync(cancellationToken);
//            }
//            logger.LogDebug("Rpc Reciving saving");
//        }
//    }

//    private const string keyLastTimestamp = "LastTimestamp";

//    private async Task<long> LastTimestampSetting(CancellationToken cancellationToken)
//    {
//        await using var db = await syncDbFactory.CreateDbContextAsync(cancellationToken);

//        var lastTimestampSetting = await db.SyncSetting.Where(x => x.Key == keyLastTimestamp).FirstOrDefaultAsync(cancellationToken);

//        if (lastTimestampSetting != null)
//        {
//            long.TryParse(lastTimestampSetting.Value, out var timestamp);
//            return timestamp;
//        }

//        return 0;
//    }

//    private async Task UpdateLastTimestampSetting(CancellationToken cancellationToken)
//    {
//        await using var db = await syncDbFactory.CreateDbContextAsync(cancellationToken);

//        var lastTimestampSetting = await db.SyncSetting.Where(x => x.Key == keyLastTimestamp).FirstOrDefaultAsync(cancellationToken);

//        long lastTimestamp = DateTime.UtcNow.Ticks;

//        if (lastTimestampSetting == null)
//        {
//            lastTimestampSetting = new SyncSetting { Key = keyLastTimestamp, Value = lastTimestamp.ToString() };
//            db.SyncSetting.Add(lastTimestampSetting);
//        }
//        else
//        {
//            lastTimestampSetting.Value = lastTimestampSetting.Value;
//        }

//        await db.SaveChangesAsync(cancellationToken);
//    }
//}
