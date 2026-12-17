using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class HouseholdItem
{
    public int ItemId { get; set; }

    public string NameEn { get; set; } = null!;

    public string? NameUr { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<MaterialAlias> MaterialAliases { get; set; } = new List<MaterialAlias>();

    public virtual ICollection<RequestItem> RequestItems { get; set; } = new List<RequestItem>();

    public virtual ICollection<MaterialCategory> Categories { get; set; } = new List<MaterialCategory>();
}
