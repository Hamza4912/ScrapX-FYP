using System.ComponentModel.DataAnnotations;

namespace ScrapX.DTOs;

public class HouseholdItemDto
{
    public int ItemId { get; set; }
    public string NameEn { get; set; } = "";
    public string? NameUr { get; set; }
    public bool IsActive { get; set; }
    public List<MaterialAliasDto> Aliases { get; set; } = [];
}

public class CreateHouseholdItemRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string NameEn { get; set; } = "";

    [StringLength(100)]
    public string? NameUr { get; set; }
}

public class UpdateHouseholdItemRequest : CreateHouseholdItemRequest
{
    public bool IsActive { get; set; } = true;
}

public class MaterialAliasDto
{
    public int AliasId { get; set; }
    public int? CategoryId { get; set; }
    public int? ItemId { get; set; }
    public string AliasText { get; set; } = "";
    public string Language { get; set; } = "en";
}

public class CreateMaterialAliasRequest
{
    public int? CategoryId { get; set; }
    public int? ItemId { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string AliasText { get; set; } = "";

    [Required, RegularExpression("^(en|ur|roman-ur)$")]
    public string Language { get; set; } = "en";
}

public class CategorySuggestionDto
{
    public int SuggestionId { get; set; }
    public int SuggestedByUserId { get; set; }
    public string SuggestedText { get; set; } = "";
    public int? ParentId { get; set; }
    public string? ParentNameEn { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}

public class CreateCategorySuggestionRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string SuggestedText { get; set; } = "";

    public int? ParentId { get; set; }
}

public class ReviewCategorySuggestionRequest
{
    [Required, RegularExpression("^(Approved|Rejected)$")]
    public string Status { get; set; } = "";
}

public class SetPinnedCategoriesRequest
{
    [Required]
    public List<int> CategoryIds { get; set; } = [];
}

public class PinnedCategoryDto
{
    public int CategoryId { get; set; }
    public string NameEn { get; set; } = "";
    public int SortOrder { get; set; }
}
