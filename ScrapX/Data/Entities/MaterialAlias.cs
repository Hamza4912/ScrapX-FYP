using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class MaterialAlias
{
    public int AliasId { get; set; }

    public int? CategoryId { get; set; }

    public int? ItemId { get; set; }

    public string AliasText { get; set; } = null!;

    public string Language { get; set; } = null!;

    public virtual MaterialCategory? Category { get; set; }

    public virtual HouseholdItem? Item { get; set; }
}
