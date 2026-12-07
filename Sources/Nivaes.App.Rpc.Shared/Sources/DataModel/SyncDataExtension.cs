namespace Nivaes.App.Rpc;

public static class SyncDataExtension
{
    extension(SyncData syncData)
    {
        public DateTime TimeStamp
        {
            get => DateTime.FromBinary(syncData.TimeStampTicks);
            set => syncData.TimeStampTicks = value.Ticks;
        }
    }
}
