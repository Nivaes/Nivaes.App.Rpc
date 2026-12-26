using System.Runtime.CompilerServices;
using Grpc.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client;
using Nivaes.App.Rpc.Protocol;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client;

internal abstract class RpcSyncDataWorker<TContext>(
        SyncClientConfiguration clientConfiguration,
        RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
        ISyncDataService syncDataService,
        RpcSyncDataSignal signal,
        ILogger<RpcSyncDataWorker<TContext>> logger)
    : BackgroundService
{
    /// <summary>
    /// Execute the backgroud service.
    /// </summary>
    /// <param name = "cancellationToken" > Cancellation token.</param>
    /// <returns>Task.</returns>
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogDebug("Rpc RpcSyncDataWorker.ExecuteAsync");

        var waitTask = signal.WaitAsync(cancellationToken).AsTask();
        var delayTask = Task.Delay(TimeSpan.FromMinutes(30), cancellationToken);

        await ReadDatas(cancellationToken);

        _ = Task.Run(() => ReceiverDatas(cancellationToken));

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var completed = await Task.WhenAny(waitTask, delayTask);

                await ProcessAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Sync RPC error");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
            }
            catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                logger.LogDebug("Rpc Cancelation RpcSyncDataWorker.ExecuteAsync");

                return;
            }
        }

        logger.LogDebug("Rpc RpcSyncDataWorker.ExecuteAsync<----------------------------Fin----------------->");
    }

    /// <summary>
    /// Process the backgroud service.
    /// Get data of buffer and send to web service.
    /// </summary>
    /// <param name = "cancellationToken" > Cancellation token.</param>
    /// <returns>Task.</returns>
    private async Task ProcessAsync(CancellationToken cancellationToken)
    {
        logger.LogDebug("Rpc RpcSyncDataWorker.ProcessAsync");

        try
        {
            await syncCacheLiteDb.UpdateLastTimestampSetting(cancellationToken);

            var syncDatas = syncCacheLiteDb.SyncGetDatas(cancellationToken);

            await syncDataService.SendData(
                syncDatas,
                clientConfiguration.IdRepository,
                clientConfiguration.IdTenant,
                clientConfiguration.IdClient,
                cancellationToken);
        }
        catch(RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
        {
            logger.LogDebug("Rpc send data cancelled");
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "Unable to send sync data");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unable to sync data");
        }
    }

    ///// <summary>
    ///// Get data for buffer database.
    ///// </summary>
    ///// <param name="cancellationToken">Cancelotion token.</param>
    ///// <returns>Enumeble with data of server.</returns>
    //private async IAsyncEnumerable<SyncData> SyncGetDatas([EnumeratorCancellation] CancellationToken cancellationToken)
    //{
    //    logger.LogDebug("Rpc RpcSyncDataWorker.SyncGetDatas");

    //    var collectionSync = syncCacheLiteDb.GetCollection<SyncData>();

    //    foreach (var item in collectionSync.FindAll())
    //    {
    //        if (cancellationToken.IsCancellationRequested)
    //        {
    //            yield break;
    //        }

    //        logger.LogTrace($"Rpc Send item: {item.Id} . {item.EntityType}");

    //        yield return item;

    //        collectionSync.Delete(item.Id);
    //    }
    //}

    /// <summary>
    /// Read datas of web service and write in database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation Token.</param>
    /// <returns>Task.</returns>
    private async Task ReadDatas(CancellationToken cancellationToken)
    {
        logger.LogDebug("Rpc RpcSyncDataWorker.ReadDatas.");

        var request = new SyncDataRequest
        {
            IdRepository = clientConfiguration.IdRepository,
            IdTenant = clientConfiguration.IdTenant,
            IdClient = clientConfiguration.IdClient,
            LastTimestampTicks = await syncCacheLiteDb.LastTimestampSetting(cancellationToken) - TimeSpan.FromMinutes(5).Ticks
        };

        var items = syncDataService.GetData(request, cancellationToken);

        try
        {
            await SaveDatas(items, cancellationToken);

            await syncCacheLiteDb.UpdateLastTimestampSetting(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RPC read datas error.");
        }
    }

    /// <summary>
    /// Receiver datas of dateservices and write in database.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private async Task ReceiverDatas(CancellationToken cancellationToken)
    {
        logger.LogDebug("Rpc RpcSyncDataWorker.ReceiverDatas.");
        var requestSend = new SyncConnectionRequest
        {
            IdRepository = clientConfiguration.IdRepository,
            IdTenant = clientConfiguration.IdTenant,
            IdClient = clientConfiguration.IdClient
        };

        var connection = syncDataService.Connect(requestSend, cancellationToken);

        try
        {
            await SaveDatas(connection, cancellationToken);
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
        {
            logger.LogDebug("Rpc connection cancelled");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RPC receiver datas error.");
        }
    }

    public abstract Task SaveDatas(IAsyncEnumerable<SyncData> items, CancellationToken cancellationToken);
}
