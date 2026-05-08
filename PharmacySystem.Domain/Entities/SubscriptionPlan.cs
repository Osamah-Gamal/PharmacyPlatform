using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class SubscriptionPlan
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم الباقة مطلوب")]
    public string PlanNameAr { get; set; } = string.Empty;
    [Required] public string PlanType { get; set; } = string.Empty; // Company, Pharmacy, Both
    public string? DescriptionAr { get; set; }
    public string? Features { get; set; } // JSON
    
    [Required] public string CurrencyCode { get; set; } = "SAR";
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public decimal SetupFee { get; set; }
    public decimal DiscountPercentage { get; set; }
    public bool IsPopular { get; set; }
    public int SortOrder { get; set; }
    
    public int? MaxUsers { get; set; }
    public int? MaxDrugs { get; set; }
    public int? MaxBranches { get; set; }
    public int? MaxInventoryItems { get; set; }
    public int? MaxEmployees { get; set; }
    
    public bool HasAIDetection { get; set; } = true;
    public bool HasAnalytics { get; set; } = true;
    public bool HasBulkOperations { get; set; } = true;
    public bool HasApiAccess { get; set; }
    public bool HasPrioritySupport { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsVisible { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
