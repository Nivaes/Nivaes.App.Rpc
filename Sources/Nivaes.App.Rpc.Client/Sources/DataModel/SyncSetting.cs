using LiteDB;

namespace Nivaes.App.Rpc.Client;

public class SyncSetting
{
    [BsonId]
    required public string Key { get; set; }
    required public string Value { get; set; }
}
