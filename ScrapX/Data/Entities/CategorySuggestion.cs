using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class CategorySuggestion
{
    public int SuggestionId { get; set; }

    public int SuggestedByUserId { get; set; }

    public string SuggestedText { get; set; } = null!;

    public int? ParentId { get; set; }

    public string Status { get; set; } = null!;

    public int? ReviewedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual MaterialCategory? Parent { get; set; }

    public virtual AppUser? ReviewedByUser { get; set; }

    public virtual AppUser SuggestedByUser { get; set; } = null!;
}
