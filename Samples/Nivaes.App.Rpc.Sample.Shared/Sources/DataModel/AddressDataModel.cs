using System;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample;

[SerializeModel]
public partial class AddressDataModel
    : DataModel
{
    public override Guid Id => IdAddress;

    required public Guid IdAddress { get; set; }

    public Guid IdUser { get; set; }

    public UserDataModel? User
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? Street
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? City
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? PostalCode
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? Country
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }
}