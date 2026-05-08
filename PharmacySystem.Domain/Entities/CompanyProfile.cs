using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacySystem.Domain.Entities;

public class CompanyProfile
{
    [Key, ForeignKey("Company")]
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public string? CommercialRegister { get; set; }
    public string? TaxNumber { get; set; }
    public string? LicenseNumber { get; set; }
    public DateTime? EstablishmentDate { get; set; }
    public string? CompanyType { get; set; }
    public decimal? Capital { get; set; }
    
    public string? Website { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Address { get; set; }
    public string? LogoUrl { get; set; }
    
    public string SubscriptionPlan { get; set; } = "Basic";
    public DateTime SubscriptionStartDate { get; set; } = DateTime.Now;
    public DateTime? SubscriptionEndDate { get; set; }
    public int MaxUsers { get; set; } = 5;
    public int MaxDrugs { get; set; } = 100;
    public int MaxBranches { get; set; } = 1;
    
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
