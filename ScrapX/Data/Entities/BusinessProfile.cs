using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace ScrapX.Data.Entities;

public partial class BusinessProfile
{
    public int BusinessId { get; set; }

    public int UserId { get; set; }

    public string BusinessType { get; set; } = null!;

    public string BusinessName { get; set; } = null!;

    public string? OwnerName { get; set; }

    public string ContactPhone { get; set; } = null!;

    public string Address { get; set; } = null!;

    public Geometry Location { get; set; } = null!;

    public decimal? CapacityKg { get; set; }

    public bool AcceptingRequests { get; set; }

    public string VerificationStatus { get; set; } = null!;

    public byte[]? CnicEncrypted { get; set; }

    public decimal? AverageRating { get; set; }

    public int RatingCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<BulkListing> BulkListingAcceptedBuyers { get; set; } = new List<BulkListing>();

    public virtual ICollection<BulkListing> BulkListingYards { get; set; } = new List<BulkListing>();

    public virtual ICollection<BusinessPhoto> BusinessPhotos { get; set; } = new List<BusinessPhoto>();

    public virtual ICollection<BusinessPinnedMaterial> BusinessPinnedMaterials { get; set; } = new List<BusinessPinnedMaterial>();

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual ICollection<ListingInterest> ListingInterests { get; set; } = new List<ListingInterest>();

    public virtual ICollection<OfferInterest> OfferInterests { get; set; } = new List<OfferInterest>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual ICollection<RecommendationLog> RecommendationLogs { get; set; } = new List<RecommendationLog>();

    public virtual ICollection<RequestInterest> RequestInterests { get; set; } = new List<RequestInterest>();

    public virtual ICollection<SavedListing> SavedListings { get; set; } = new List<SavedListing>();

    public virtual ICollection<ScrapOffer> ScrapOfferAcceptedYards { get; set; } = new List<ScrapOffer>();

    public virtual ICollection<ScrapOffer> ScrapOfferShops { get; set; } = new List<ScrapOffer>();

    public virtual ICollection<ScrapRequest> ScrapRequests { get; set; } = new List<ScrapRequest>();

    public virtual AppUser User { get; set; } = null!;

    public virtual ICollection<VerificationRecord> VerificationRecords { get; set; } = new List<VerificationRecord>();

    public virtual ICollection<MaterialCategory> Categories { get; set; } = new List<MaterialCategory>();
}
