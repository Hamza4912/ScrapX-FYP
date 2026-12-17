using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class MaterialCategory
{
    public int CategoryId { get; set; }

    public int? ParentId { get; set; }

    public int Depth { get; set; }

    public string NameEn { get; set; } = null!;

    public string? NameUr { get; set; }

    public string DefaultUnit { get; set; } = null!;

    public string Path { get; set; } = null!;

    public bool IsUnsorted { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BusinessPinnedMaterial> BusinessPinnedMaterials { get; set; } = new List<BusinessPinnedMaterial>();

    public virtual ICollection<CategorySuggestion> CategorySuggestions { get; set; } = new List<CategorySuggestion>();

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual ICollection<MaterialCategory> InverseParent { get; set; } = new List<MaterialCategory>();

    public virtual ICollection<MaterialAlias> MaterialAliases { get; set; } = new List<MaterialAlias>();

    public virtual MaterialCategory? Parent { get; set; }

    public virtual ICollection<RequestItem> RequestItems { get; set; } = new List<RequestItem>();

    public virtual ICollection<ScrapRequest> ScrapRequests { get; set; } = new List<ScrapRequest>();

    public virtual ICollection<SeasonalDemandRule> SeasonalDemandRules { get; set; } = new List<SeasonalDemandRule>();

    public virtual ICollection<TransactionRecord> TransactionRecords { get; set; } = new List<TransactionRecord>();

    public virtual ICollection<BusinessProfile> Businesses { get; set; } = new List<BusinessProfile>();

    public virtual ICollection<HouseholdItem> Items { get; set; } = new List<HouseholdItem>();
}
