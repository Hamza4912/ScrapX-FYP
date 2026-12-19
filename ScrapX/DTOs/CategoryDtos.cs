using System.ComponentModel.DataAnnotations;

namespace ScrapX.DTOs;

public class CategoryDto
{
    public int CategoryId { get; set; }
    public int? ParentId { get; set; }
    public int Depth { get; set; }
    public string NameEn { get; set; } = "";
    public string? NameUr { get; set; }
    public string DefaultUnit { get; set; } = "kg";
    public bool IsUnsorted { get; set; }
    public bool IsActive { get; set; }
}

public class CategoryTreeDto : CategoryDto
{
    public List<CategoryTreeDto> Children { get; set; } = [];
}

public class CreateCategoryRequest
{
    public int? ParentId { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string NameEn { get; set; } = "";

    [StringLength(100)]
    public string? NameUr { get; set; }

    [RegularExpression("^(kg|mann|ton|piece)$",
        ErrorMessage = "Default unit must be one of: kg, mann, ton, piece.")]
    public string DefaultUnit { get; set; } = "kg";

    public bool IsUnsorted { get; set; }
}

public class UpdateCategoryRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string NameEn { get; set; } = "";

    [StringLength(100)]
    public string? NameUr { get; set; }

    [RegularExpression("^(kg|mann|ton|piece)$",
        ErrorMessage = "Default unit must be one of: kg, mann, ton, piece.")]
    public string DefaultUnit { get; set; } = "kg";

    public bool IsUnsorted { get; set; }
    public bool IsActive { get; set; } = true;
}

public class MoveCategoryRequest
{
    /// <summary>The new parent category. Null moves the category to the top level.</summary>
    public int? NewParentId { get; set; }
}