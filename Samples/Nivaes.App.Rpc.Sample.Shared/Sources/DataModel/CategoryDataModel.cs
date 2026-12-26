using System;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample;

[SerializeModel]
public partial class CategoryDataModel
    : DataModel
{
    public override Guid Id => IdCategory;

    required public Guid IdCategory { get; set; }

    public Guid? IdParentCategory { get; set; }

    public CategoryDataModel? ParentCategory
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

    public int SortOrder
    {
        get => field;
        set => base.SetProperty(ref field, value);
    }
}