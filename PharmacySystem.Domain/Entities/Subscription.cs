using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Subscription
{
    public int Id { get; set; }
    [Required] public string SubscriptionNumber { get; set; } = string.Empty;
    [Required] public string SubscriberType { get; set; } = string.Empty;
    
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
    public int? PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    
    [Required] public int PlanId { get; set; }
    public SubscriptionPlan? Plan { get; set; }
    public string PlanNameAr { get; set; } = string.Empty;
    public string PlanType { get; set; } = string.Empty;
    
    [Required] public string PeriodType { get; set; } = "Monthly";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsTrial { get; set; }
    public DateTime? TrialEndDate { get; set; }
    
    public decimal Price { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "SAR";
    
    public string Status { get; set; } = "Active";
    public bool AutoRenew { get; set; } = true;
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    
    public int? MaxUsers { get; set; }
    public int? MaxDrugs { get; set; }
    public int? MaxInventoryItems { get; set; }
    public int? MaxEmployees { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
