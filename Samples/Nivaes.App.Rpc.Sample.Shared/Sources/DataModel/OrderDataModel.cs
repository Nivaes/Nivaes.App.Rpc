using System;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample;

[SerializeModel]
public partial class OrderDataModel
    : DataModel
{
    public override Guid Id => IdOrder;

    required public Guid IdOrder { get; set; }

    public Guid IdUser { get; set; }

    public Guid IdAddress { get; set; }

    public Guid IdProduct { get; set; }

    public UserDataModel? User
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public AddressDataModel? Address
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public ProductDataModel? Product
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? OrderNumber
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? Status
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public decimal Total
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }
}