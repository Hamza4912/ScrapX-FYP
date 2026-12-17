using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ScrapX.Data.Entities;

namespace ScrapX.Data;

public partial class ScrapXContext : DbContext
{
    public ScrapXContext(DbContextOptions<ScrapXContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<BulkListing> BulkListings { get; set; }

    public virtual DbSet<BusinessPhoto> BusinessPhotos { get; set; }

    public virtual DbSet<BusinessPinnedMaterial> BusinessPinnedMaterials { get; set; }

    public virtual DbSet<BusinessProfile> BusinessProfiles { get; set; }

    public virtual DbSet<CategorySuggestion> CategorySuggestions { get; set; }

    public virtual DbSet<DeviceToken> DeviceTokens { get; set; }

    public virtual DbSet<EntityReference> EntityReferences { get; set; }

    public virtual DbSet<HouseholdItem> HouseholdItems { get; set; }

    public virtual DbSet<InventoryItem> InventoryItems { get; set; }

    public virtual DbSet<InventoryTransaction> InventoryTransactions { get; set; }

    public virtual DbSet<ListingImage> ListingImages { get; set; }

    public virtual DbSet<ListingInterest> ListingInterests { get; set; }

    public virtual DbSet<ListingItem> ListingItems { get; set; }

    public virtual DbSet<MaterialAlias> MaterialAliases { get; set; }

    public virtual DbSet<MaterialCategory> MaterialCategories { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OfferImage> OfferImages { get; set; }

    public virtual DbSet<OfferInterest> OfferInterests { get; set; }

    public virtual DbSet<OfferItem> OfferItems { get; set; }

    public virtual DbSet<QualityGrade> QualityGrades { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<RecommendationLog> RecommendationLogs { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<RequestInterest> RequestInterests { get; set; }

    public virtual DbSet<RequestItem> RequestItems { get; set; }

    public virtual DbSet<SavedListing> SavedListings { get; set; }

    public virtual DbSet<ScrapOffer> ScrapOffers { get; set; }

    public virtual DbSet<ScrapRequest> ScrapRequests { get; set; }

    public virtual DbSet<ScrapRequestImage> ScrapRequestImages { get; set; }

    public virtual DbSet<SeasonalDemandRule> SeasonalDemandRules { get; set; }

    public virtual DbSet<StatusHistory> StatusHistories { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<TransactionRecord> TransactionRecords { get; set; }

    public virtual DbSet<VerificationRecord> VerificationRecords { get; set; }

    public virtual DbSet<VoiceExtractionLog> VoiceExtractionLogs { get; set; }

    public virtual DbSet<vw_StockByGroup> vw_StockByGroups { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__AppUser__1788CC4CE808C8C4");

            entity.ToTable("AppUser", tb => tb.HasTrigger("trg_AppUser_PreventInvalidRoleChange"));

            entity.HasIndex(e => e.Phone, "UQ__AppUser__5C7E359EEB566B0E").IsUnique();

            entity.HasIndex(e => e.Email, "UX_AppUser_Email")
                .IsUnique()
                .HasFilter("([Email] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Language)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("en")
                .IsFixedLength();
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ProfilePhotoUrl).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Active");
            entity.Property(e => e.UserRole)
                .HasMaxLength(12)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AuditLog__5E54864830A057CF");

            entity.ToTable("AuditLog");

            entity.HasIndex(e => e.CreatedAt, "IX_AuditLog_Time").IsDescending();

            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EntityId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntityType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IpAddress)
                .HasMaxLength(45)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__AuditLog__UserId__1A9EF37A");
        });

        modelBuilder.Entity<BulkListing>(entity =>
        {
            entity.HasKey(e => e.ListingId).HasName("PK__BulkList__BF3EBED034BC94D1");

            entity.ToTable("BulkListing", tb => tb.HasTrigger("trg_BulkListing_ValidateBusinessTypes"));

            entity.HasIndex(e => new { e.Status, e.CreatedAt }, "IX_BulkListing_Status").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Open");

            entity.HasOne(d => d.AcceptedBuyer).WithMany(p => p.BulkListingAcceptedBuyers)
                .HasForeignKey(d => d.AcceptedBuyerId)
                .HasConstraintName("FK__BulkListi__Accep__5224328E");

            entity.HasOne(d => d.Yard).WithMany(p => p.BulkListingYards)
                .HasForeignKey(d => d.YardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BulkListi__YardI__4F47C5E3");
        });

        modelBuilder.Entity<BusinessPhoto>(entity =>
        {
            entity.HasKey(e => e.PhotoId).HasName("PK__Business__21B7B5E2FFF89E66");

            entity.ToTable("BusinessPhoto");

            entity.Property(e => e.PhotoUrl).HasMaxLength(500);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Business).WithMany(p => p.BusinessPhotos)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BusinessP__Busin__5165187F");
        });

        modelBuilder.Entity<BusinessPinnedMaterial>(entity =>
        {
            entity.HasKey(e => new { e.BusinessId, e.CategoryId }).HasName("PK__Business__507A30CE97D647FC");

            entity.ToTable("BusinessPinnedMaterial");

            entity.HasOne(d => d.Business).WithMany(p => p.BusinessPinnedMaterials)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BusinessP__Busin__778AC167");

            entity.HasOne(d => d.Category).WithMany(p => p.BusinessPinnedMaterials)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BusinessP__Categ__787EE5A0");
        });

        modelBuilder.Entity<BusinessProfile>(entity =>
        {
            entity.HasKey(e => e.BusinessId).HasName("PK__Business__F1EAA36E0424B7E2");

            entity.ToTable("BusinessProfile", tb => tb.HasTrigger("trg_BusinessProfile_ValidateUserRole"));

            entity.HasIndex(e => new { e.BusinessType, e.VerificationStatus, e.AcceptingRequests }, "IX_BusinessProfile_Match");

            entity.HasIndex(e => e.Location, "SIX_BusinessProfile_Location");

            entity.HasIndex(e => e.UserId, "UQ__Business__1788CC4DF58ECAF0").IsUnique();

            entity.Property(e => e.AcceptingRequests).HasDefaultValue(true);
            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.AverageRating).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.BusinessName).HasMaxLength(150);
            entity.Property(e => e.BusinessType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CapacityKg).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.CnicEncrypted).HasMaxLength(256);
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OwnerName).HasMaxLength(100);
            entity.Property(e => e.VerificationStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.User).WithOne(p => p.BusinessProfile)
                .HasForeignKey<BusinessProfile>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BusinessP__UserI__47DBAE45");

            entity.HasMany(d => d.Categories).WithMany(p => p.Businesses)
                .UsingEntity<Dictionary<string, object>>(
                    "BusinessMaterial",
                    r => r.HasOne<MaterialCategory>().WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BusinessM__Categ__74AE54BC"),
                    l => l.HasOne<BusinessProfile>().WithMany()
                        .HasForeignKey("BusinessId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BusinessM__Busin__73BA3083"),
                    j =>
                    {
                        j.HasKey("BusinessId", "CategoryId").HasName("PK__Business__507A30CE5251D6FA");
                        j.ToTable("BusinessMaterial");
                    });
        });

        modelBuilder.Entity<CategorySuggestion>(entity =>
        {
            entity.HasKey(e => e.SuggestionId).HasName("PK__Category__940995087107CB70");

            entity.ToTable("CategorySuggestion");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Pending");
            entity.Property(e => e.SuggestedText).HasMaxLength(100);

            entity.HasOne(d => d.Parent).WithMany(p => p.CategorySuggestions)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK__CategoryS__Paren__7D439ABD");

            entity.HasOne(d => d.ReviewedByUser).WithMany(p => p.CategorySuggestionReviewedByUsers)
                .HasForeignKey(d => d.ReviewedByUserId)
                .HasConstraintName("FK__CategoryS__Revie__00200768");

            entity.HasOne(d => d.SuggestedByUser).WithMany(p => p.CategorySuggestionSuggestedByUsers)
                .HasForeignKey(d => d.SuggestedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CategoryS__Sugge__7C4F7684");
        });

        modelBuilder.Entity<DeviceToken>(entity =>
        {
            entity.HasKey(e => e.DeviceTokenId).HasName("PK__DeviceTo__2373DCB7598FB79D");

            entity.ToTable("DeviceToken");

            entity.HasIndex(e => e.Token, "UQ__DeviceTo__1EB4F8172DA4FD81").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Platform)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.DeviceTokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DeviceTok__UserI__4222D4EF");
        });

        modelBuilder.Entity<EntityReference>(entity =>
        {
            entity.HasKey(e => e.ReferenceId).HasName("PK__EntityRe__E1A99A198480C585");

            entity.ToTable("EntityReference");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "UQ_EntityReference").IsUnique();

            entity.Property(e => e.EntityType)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HouseholdItem>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__Househol__727E838B97B06A23");

            entity.ToTable("HouseholdItem");

            entity.HasIndex(e => e.NameEn, "UQ__Househol__EE1C70AF184A8493").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NameEn).HasMaxLength(100);
            entity.Property(e => e.NameUr).HasMaxLength(100);

            entity.HasMany(d => d.Categories).WithMany(p => p.Items)
                .UsingEntity<Dictionary<string, object>>(
                    "ItemMaterialMap",
                    r => r.HasOne<MaterialCategory>().WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ItemMater__Categ__6B24EA82"),
                    l => l.HasOne<HouseholdItem>().WithMany()
                        .HasForeignKey("ItemId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ItemMater__ItemI__6A30C649"),
                    j =>
                    {
                        j.HasKey("ItemId", "CategoryId").HasName("PK__ItemMate__D3EE102BE7243753");
                        j.ToTable("ItemMaterialMap");
                    });
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PK__Inventor__F5FDE6B33747826B");

            entity.ToTable("InventoryItem");

            entity.HasIndex(e => new { e.BusinessId, e.CategoryId, e.QualityId }, "UQ_Inventory").IsUnique();

            entity.Property(e => e.QualityId).HasDefaultValue(1);
            entity.Property(e => e.QuantityKg).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.ReservedKg).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.RowVer)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Business).WithMany(p => p.InventoryItems)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Busin__2645B050");

            entity.HasOne(d => d.Category).WithMany(p => p.InventoryItems)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Categ__2739D489");

            entity.HasOne(d => d.Quality).WithMany(p => p.InventoryItems)
                .HasForeignKey(d => d.QualityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Quali__29221CFB");
        });

        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Inventor__55433A6BE1213129");

            entity.ToTable("InventoryTransaction", tb => tb.HasTrigger("trg_InventoryTransaction_ValidateOwnership"));

            entity.HasIndex(e => new { e.InventoryId, e.CreatedAt }, "IX_InvTxn_Inventory").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.QuantityChangeKg).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Reason).HasMaxLength(200);
            entity.Property(e => e.SourceType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TxnType)
                .HasMaxLength(12)
                .IsUnicode(false);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK__Inventory__Creat__3493CFA7");

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Inven__31B762FC");
        });

        modelBuilder.Entity<ListingImage>(entity =>
        {
            entity.HasKey(e => e.ListingImageId).HasName("PK__ListingI__C6DC6D87273B74BB");

            entity.ToTable("ListingImage");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingImages)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ListingIm__Listi__5AB9788F");
        });

        modelBuilder.Entity<ListingInterest>(entity =>
        {
            entity.HasKey(e => e.InterestId).HasName("PK__ListingI__20832C67C6A0E757");

            entity.ToTable("ListingInterest", tb => tb.HasTrigger("trg_ListingInterest_ValidateBuyerType"));

            entity.HasIndex(e => new { e.ListingId, e.BuyerId }, "UQ_ListingInterest").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Message).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Active");
            entity.Property(e => e.WantedQuantityKg).HasColumnType("decimal(14, 2)");

            entity.HasOne(d => d.Buyer).WithMany(p => p.ListingInterests)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ListingIn__Buyer__5F7E2DAC");

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingInterests)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ListingIn__Listi__5E8A0973");
        });

        modelBuilder.Entity<ListingItem>(entity =>
        {
            entity.HasKey(e => e.ListingItemId).HasName("PK__ListingI__CB5D0E5A3FEC6658");

            entity.ToTable("ListingItem", tb => tb.HasTrigger("trg_ListingItem_ValidateOwnership"));

            entity.Property(e => e.ActualQuantityKg).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.PriceMaxPerKg).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PriceMinPerKg).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.QuantityKg).HasColumnType("decimal(14, 2)");

            entity.HasOne(d => d.Inventory).WithMany(p => p.ListingItems)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ListingIt__Inven__56E8E7AB");

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingItems)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ListingIt__Listi__55F4C372");
        });

        modelBuilder.Entity<MaterialAlias>(entity =>
        {
            entity.HasKey(e => e.AliasId).HasName("PK__Material__7DBDAF6C0AB349DD");

            entity.ToTable("MaterialAlias");

            entity.HasIndex(e => e.AliasText, "IX_MaterialAlias_Text");

            entity.Property(e => e.AliasText).HasMaxLength(100);
            entity.Property(e => e.Language)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Category).WithMany(p => p.MaterialAliases)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__MaterialA__Categ__6E01572D");

            entity.HasOne(d => d.Item).WithMany(p => p.MaterialAliases)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK__MaterialA__ItemI__6EF57B66");
        });

        modelBuilder.Entity<MaterialCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Material__19093A0BDE70CCDD");

            entity.ToTable("MaterialCategory");

            entity.HasIndex(e => new { e.ParentId, e.NameEn }, "UQ_MaterialCategory").IsUnique();

            entity.Property(e => e.DefaultUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("kg");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NameEn).HasMaxLength(100);
            entity.Property(e => e.NameUr).HasMaxLength(100);
            entity.Property(e => e.Path).IsUnicode(false);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK__MaterialC__Paren__5BE2A6F2");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E1282D28736");

            entity.ToTable("Notification");

            entity.HasIndex(e => new { e.UserId, e.IsRead, e.CreatedAt }, "IX_Notification_User").IsDescending(false, false, true);

            entity.Property(e => e.Body).HasMaxLength(400);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NotifType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RelatedType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Title).HasMaxLength(150);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Notificat__UserI__04AFB25B");
        });

        modelBuilder.Entity<OfferImage>(entity =>
        {
            entity.HasKey(e => e.OfferImageId).HasName("PK__OfferIma__02656CDD5DB4ECA5");

            entity.ToTable("OfferImage");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);

            entity.HasOne(d => d.Offer).WithMany(p => p.OfferImages)
                .HasForeignKey(d => d.OfferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OfferImag__Offer__44CA3770");
        });

        modelBuilder.Entity<OfferInterest>(entity =>
        {
            entity.HasKey(e => e.InterestId).HasName("PK__OfferInt__20832C67BCED403B");

            entity.ToTable("OfferInterest", tb => tb.HasTrigger("trg_OfferInterest_ValidateYardType"));

            entity.HasIndex(e => new { e.OfferId, e.YardId }, "UQ_OfferInterest").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Message).HasMaxLength(200);
            entity.Property(e => e.Rate).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Offer).WithMany(p => p.OfferInterests)
                .HasForeignKey(d => d.OfferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OfferInte__Offer__489AC854");

            entity.HasOne(d => d.Yard).WithMany(p => p.OfferInterests)
                .HasForeignKey(d => d.YardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OfferInte__YardI__498EEC8D");
        });

        modelBuilder.Entity<OfferItem>(entity =>
        {
            entity.HasKey(e => e.OfferItemId).HasName("PK__OfferIte__51A478AD6864B587");

            entity.ToTable("OfferItem", tb => tb.HasTrigger("trg_OfferItem_ValidateOwnership"));

            entity.Property(e => e.ActualQuantityKg).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.ExpectedRate).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.QuantityKg).HasColumnType("decimal(14, 2)");

            entity.HasOne(d => d.Inventory).WithMany(p => p.OfferItems)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OfferItem__Inven__40F9A68C");

            entity.HasOne(d => d.Offer).WithMany(p => p.OfferItems)
                .HasForeignKey(d => d.OfferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OfferItem__Offer__40058253");
        });

        modelBuilder.Entity<QualityGrade>(entity =>
        {
            entity.HasKey(e => e.QualityId).HasName("PK__QualityG__0B22BB4E8DBE3959");

            entity.ToTable("QualityGrade");

            entity.HasIndex(e => e.NameEn, "UQ__QualityG__EE1C70AF8B6C49B9").IsUnique();

            entity.Property(e => e.NameEn).HasMaxLength(50);
            entity.Property(e => e.NameUr).HasMaxLength(50);
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasKey(e => e.RatingId).HasName("PK__Rating__FCCDF87C8FE15644");

            entity.ToTable("Rating", tb => tb.HasTrigger("trg_Rating_ValidateParties"));

            entity.HasIndex(e => e.RequestId, "UQ__Rating__33A8517B49F40D43").IsUnique();

            entity.Property(e => e.Comment).HasMaxLength(300);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Business).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rating__Business__7755B73D");

            entity.HasOne(d => d.Customer).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rating__Customer__76619304");

            entity.HasOne(d => d.Request).WithOne(p => p.Rating)
                .HasForeignKey<Rating>(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rating__RequestI__756D6ECB");
        });

        modelBuilder.Entity<RecommendationLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Recommen__5E548648BA237251");

            entity.ToTable("RecommendationLog");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ItemType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Score).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.Shown).HasDefaultValue(true);

            entity.HasOne(d => d.Business).WithMany(p => p.RecommendationLogs)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Recommend__Busin__13F1F5EB");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__Report__D5BD4805EA960723");

            entity.ToTable("Report");

            entity.Property(e => e.AdminNote).HasMaxLength(300);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Reason).HasMaxLength(300);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("New");
            entity.Property(e => e.TargetType)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.ReporterUser).WithMany(p => p.ReportReporterUsers)
                .HasForeignKey(d => d.ReporterUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Report__Reporter__7D0E9093");

            entity.HasOne(d => d.ResolvedByUser).WithMany(p => p.ReportResolvedByUsers)
                .HasForeignKey(d => d.ResolvedByUserId)
                .HasConstraintName("FK__Report__Resolved__00DF2177");
        });

        modelBuilder.Entity<RequestInterest>(entity =>
        {
            entity.HasKey(e => e.InterestId).HasName("PK__RequestI__20832C6762858269");

            entity.ToTable("RequestInterest", tb => tb.HasTrigger("trg_RequestInterest_ValidateShopType"));

            entity.HasIndex(e => new { e.RequestId, e.ShopId }, "UQ_RequestInterest").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EstimatedRate).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Note).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestInterests)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RequestIn__Reque__19DFD96B");

            entity.HasOne(d => d.Shop).WithMany(p => p.RequestInterests)
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RequestIn__ShopI__1AD3FDA4");
        });

        modelBuilder.Entity<RequestItem>(entity =>
        {
            entity.HasKey(e => e.RequestItemId).HasName("PK__RequestI__3F51AD570CED5E64");

            entity.ToTable("RequestItem");

            entity.Property(e => e.Quantity).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Category).WithMany(p => p.RequestItems)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__RequestIt__Categ__0F624AF8");

            entity.HasOne(d => d.Item).WithMany(p => p.RequestItems)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK__RequestIt__ItemI__0E6E26BF");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestItems)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RequestIt__Reque__0D7A0286");
        });

        modelBuilder.Entity<SavedListing>(entity =>
        {
            entity.HasKey(e => new { e.BuyerId, e.ListingId }).HasName("PK__SavedLis__50722DC76F1132D6");

            entity.ToTable("SavedListing", tb => tb.HasTrigger("trg_SavedListing_ValidateBuyerType"));

            entity.Property(e => e.SavedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Buyer).WithMany(p => p.SavedListings)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SavedList__Buyer__65370702");

            entity.HasOne(d => d.Listing).WithMany(p => p.SavedListings)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SavedList__Listi__662B2B3B");
        });

        modelBuilder.Entity<ScrapOffer>(entity =>
        {
            entity.HasKey(e => e.OfferId).HasName("PK__ScrapOff__8EBCF091CB93D905");

            entity.ToTable("ScrapOffer", tb => tb.HasTrigger("trg_ScrapOffer_ValidateBusinessTypes"));

            entity.HasIndex(e => new { e.Status, e.ExpiresAt }, "IX_ScrapOffer_Status");

            entity.HasIndex(e => e.Location, "SIX_ScrapOffer_Location");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Notes).HasMaxLength(300);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Open");

            entity.HasOne(d => d.AcceptedYard).WithMany(p => p.ScrapOfferAcceptedYards)
                .HasForeignKey(d => d.AcceptedYardId)
                .HasConstraintName("FK__ScrapOffe__Accep__3B40CD36");

            entity.HasOne(d => d.Shop).WithMany(p => p.ScrapOfferShops)
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ScrapOffe__ShopI__3864608B");
        });

        modelBuilder.Entity<ScrapRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__ScrapReq__33A8517A7DEF0D26");

            entity.ToTable("ScrapRequest", tb => tb.HasTrigger("trg_ScrapRequest_ValidateParties"));

            entity.HasIndex(e => new { e.CustomerId, e.CreatedAt }, "IX_ScrapRequest_Customer").IsDescending(false, true);

            entity.HasIndex(e => new { e.Status, e.ExpiresAt }, "IX_ScrapRequest_Status");

            entity.HasIndex(e => e.Location, "SIX_ScrapRequest_Location");

            entity.Property(e => e.AreaLabel).HasMaxLength(150);
            entity.Property(e => e.CancelReason).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EstimatedQuantity).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExactAddress).HasMaxLength(300);
            entity.Property(e => e.LandmarkNote).HasMaxLength(200);
            entity.Property(e => e.PreferredPickup).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Open");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.AcceptedBusiness).WithMany(p => p.ScrapRequests)
                .HasForeignKey(d => d.AcceptedBusinessId)
                .HasConstraintName("FK__ScrapRequ__Accep__08B54D69");

            entity.HasOne(d => d.Category).WithMany(p => p.ScrapRequests)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__ScrapRequ__Categ__04E4BC85");

            entity.HasOne(d => d.Customer).WithMany(p => p.ScrapRequests)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ScrapRequ__Custo__03F0984C");
        });

        modelBuilder.Entity<ScrapRequestImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("PK__ScrapReq__7516F70C2E305135");

            entity.ToTable("ScrapRequestImage");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Request).WithMany(p => p.ScrapRequestImages)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ScrapRequ__Reque__14270015");
        });

        modelBuilder.Entity<SeasonalDemandRule>(entity =>
        {
            entity.HasKey(e => e.RuleId).HasName("PK__Seasonal__110458E265177910");

            entity.ToTable("SeasonalDemandRule");

            entity.HasIndex(e => new { e.CategoryId, e.MonthNo }, "UQ_SeasonalRule").IsUnique();

            entity.Property(e => e.Weight)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(4, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.SeasonalDemandRules)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SeasonalD__Categ__0F2D40CE");
        });

        modelBuilder.Entity<StatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__StatusHi__4D7B4ABDB5DA1DDC");

            entity.ToTable("StatusHistory");

            entity.HasIndex(e => new { e.EntityType, e.EntityId, e.ChangedAt }, "IX_StatusHistory_Entity");

            entity.Property(e => e.ChangedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EntityType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FromStatus)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Reason).HasMaxLength(200);
            entity.Property(e => e.ToStatus)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.StatusHistories)
                .HasForeignKey(d => d.ChangedByUserId)
                .HasConstraintName("FK__StatusHis__Chang__2180FB33");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingKey).HasName("PK__SystemSe__01E719AC262825D1");

            entity.ToTable("SystemSetting");

            entity.Property(e => e.SettingKey)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.SettingValue).HasMaxLength(200);
        });

        modelBuilder.Entity<TransactionRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Transact__FBDF78E946B61698");

            entity.ToTable("TransactionRecord");

            entity.HasIndex(e => new { e.OccurredAt, e.CategoryId }, "IX_Record_Time");

            entity.Property(e => e.DealType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OccurredAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.QualityId).HasDefaultValue(1);
            entity.Property(e => e.QuantityKg).HasColumnType("decimal(14, 2)");

            entity.HasOne(d => d.BuyerUser).WithMany(p => p.TransactionRecordBuyerUsers)
                .HasForeignKey(d => d.BuyerUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacti__Buyer__6BE40491");

            entity.HasOne(d => d.Category).WithMany(p => p.TransactionRecords)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacti__Categ__6CD828CA");

            entity.HasOne(d => d.Quality).WithMany(p => p.TransactionRecords)
                .HasForeignKey(d => d.QualityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacti__Quali__6EC0713C");

            entity.HasOne(d => d.SellerUser).WithMany(p => p.TransactionRecordSellerUsers)
                .HasForeignKey(d => d.SellerUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacti__Selle__6AEFE058");
        });

        modelBuilder.Entity<VerificationRecord>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__Verifica__306D490775A26388");

            entity.ToTable("VerificationRecord");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Outcome)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Reason).HasMaxLength(300);

            entity.HasOne(d => d.Business).WithMany(p => p.VerificationRecords)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Verificat__Busin__5535A963");

            entity.HasOne(d => d.VisitedByUser).WithMany(p => p.VerificationRecords)
                .HasForeignKey(d => d.VisitedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Verificat__Visit__5629CD9C");
        });

        modelBuilder.Entity<VoiceExtractionLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__VoiceExt__5E548648B70ECE32");

            entity.ToTable("VoiceExtractionLog");

            entity.Property(e => e.Confidence).HasColumnType("decimal(4, 3)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Transcript).HasMaxLength(1000);

            entity.HasOne(d => d.User).WithMany(p => p.VoiceExtractionLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__VoiceExtr__UserI__09746778");
        });

        modelBuilder.Entity<vw_StockByGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StockByGroup");

            entity.Property(e => e.GroupName).HasMaxLength(100);
            entity.Property(e => e.TotalKg).HasColumnType("decimal(38, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
