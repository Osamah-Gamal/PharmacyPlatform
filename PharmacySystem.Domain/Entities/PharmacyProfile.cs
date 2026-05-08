using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacySystem.Domain.Entities;

public class PharmacyProfile
{
    [Key, ForeignKey("Pharmacy")]
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }

    public string? OwnerName { get; set; }
    public string? OwnerNationalId { get; set; }
    public string? OwnerPhone { get; set; }
    public string? OwnerEmail { get; set; }
    
    public DateTime? LicenseIssueDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public string? LicenseAuthority { get; set; }
    
    public string? PharmacyType { get; set; }
    public string? ChainName { get; set; }
    public int EmployeeCount { get; set; }
    public int PharmacistCount { get; set; }
    public bool HasLaboratory { get; set; }
    public bool HasEmergencyService { get; set; }
    
    public string SubscriptionPlan { get; set; } = "Basic";
    public DateTime SubscriptionStartDate { get; set; } = DateTime.Now;
    public DateTime? SubscriptionEndDate { get; set; }
    public int MaxInventoryItems { get; set; } = 1000;
    public int MaxEmployees { get; set; } = 10;
    
    public string? Settings { get; set; } // JSON
    public bool IsVerified { get; set; }
    public string? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
