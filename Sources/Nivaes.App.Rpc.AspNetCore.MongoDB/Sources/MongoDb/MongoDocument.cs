namespace Nivaes.App.Rpc.AspNetCore.MongoDB;

public class MongoDocument
{
    required public Guid Id { get; set; }

    //required public string EntityType { get; set; }

    //required public BsonBinaryData DataItem { get; set; }

    required public IRpcDataModel? DataItem { get; set; }

    required public long TimeStampTicks { get; set; }
}
