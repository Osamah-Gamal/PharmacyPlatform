using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class SubscriptionRenewalRequest
{
    public int Id { get; set; }
    
    [Required] 
    public string SubscriberType { get; set; } = string.Empty; // Pharmacy, Company
    
    public int? PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
    
    public int SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }
    
    [Required] 
    public string RequestedPeriod { get; set; } = "Monthly"; // Monthly, Yearly
    
    public decimal Amount { get; set; }
    
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    
    public string? AdminNotes { get; set; }
    public string? RejectionReason { get; set; }
    
    public string? RequestedByUserId { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
