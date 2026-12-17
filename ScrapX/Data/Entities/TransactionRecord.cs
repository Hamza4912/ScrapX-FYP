using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class TransactionRecord
{
    public long RecordId { get; set; }

    public string DealType { get; set; } = null!;

    public int DealId { get; set; }

    public int SellerUserId { get; set; }

    public int BuyerUserId { get; set; }

    public int CategoryId { get; set; }

    public int QualityId { get; set; }

    public decimal QuantityKg { get; set; }

    public DateTime OccurredAt { get; set; }

    public virtual AppUser BuyerUser { get; set; } = null!;

    public virtual MaterialCategory Category { get; set; } = null!;

    public virtual QualityGrade Quality { get; set; } = null!;

    public virtual AppUser SellerUser { get; set; } = null!;
}
