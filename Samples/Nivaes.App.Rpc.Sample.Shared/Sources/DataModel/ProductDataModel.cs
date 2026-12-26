using System;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample;

[SerializeModel]
public partial class ProductDataModel
    : DataModel
{
    public override Guid Id => IdProduct;

    required public Guid IdProduct { get; set; }

    public Guid IdCategory { get; set; }

    public CategoryDataModel? Category
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? Name
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public string? Description
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public decimal Price
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }

    public bool IsAvailable
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }
}