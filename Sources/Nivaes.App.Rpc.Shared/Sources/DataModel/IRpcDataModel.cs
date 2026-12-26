namespace Nivaes.App.Rpc;

public interface IRpcDataModel
{
    Guid Id { get; }

    //Guid IdTenant { get; init; }

    long DateTimeStampTicks { get; set; }

    long? DeleteDateTimeStampTicks { get; set; }
}
