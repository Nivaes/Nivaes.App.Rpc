using System;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample;

[SerializeModel]
public partial class InventoryDataModel
    : DataModel
{
    public override Guid Id => IdInventory;

    required public Guid IdInventory { get; set; }

    public Guid IdProduct { get; set; }

    public ProductDataModel? Product
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public int Quantity
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? Location
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }
}