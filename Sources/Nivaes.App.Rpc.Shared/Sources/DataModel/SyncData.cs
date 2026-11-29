namespace Nivaes.App.Rpc;

public class SyncData
{
    required public Guid Id { get; set; }

    required public string EntityType { get; set; }

    required public byte[] Data { get; set; } = [];

    public DateTime TimeStamp
    {
        get => DateTime.FromBinary(TimeStampTicks);
        set => TimeStampTicks = value.Ticks;
    }

    required public long TimeStampTicks { get; set; }
}
