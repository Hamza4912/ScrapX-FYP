using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class AppUser
{
    public int UserId { get; set; }

    public string UserRole { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string PasswordHash { get; set; } = null!;

    public bool IsPhoneVerified { get; set; }

    public string Status { get; set; } = null!;

    public string Language { get; set; } = null!;

    public string? ProfilePhotoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual BusinessProfile? BusinessProfile { get; set; }

    public virtual ICollection<CategorySuggestion> CategorySuggestionReviewedByUsers { get; set; } = new List<CategorySuggestion>();

    public virtual ICollection<CategorySuggestion> CategorySuggestionSuggestedByUsers { get; set; } = new List<CategorySuggestion>();

    public virtual ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual ICollection<Report> ReportReporterUsers { get; set; } = new List<Report>();

    public virtual ICollection<Report> ReportResolvedByUsers { get; set; } = new List<Report>();

    public virtual ICollection<ScrapRequest> ScrapRequests { get; set; } = new List<ScrapRequest>();

    public virtual ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();

    public virtual ICollection<TransactionRecord> TransactionRecordBuyerUsers { get; set; } = new List<TransactionRecord>();

    public virtual ICollection<TransactionRecord> TransactionRecordSellerUsers { get; set; } = new List<TransactionRecord>();

    public virtual ICollection<VerificationRecord> VerificationRecords { get; set; } = new List<VerificationRecord>();

    public virtual ICollection<VoiceExtractionLog> VoiceExtractionLogs { get; set; } = new List<VoiceExtractionLog>();
}
