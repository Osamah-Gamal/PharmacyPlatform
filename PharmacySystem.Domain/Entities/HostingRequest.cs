using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class HostingRequest
{
    public int Id { get; set; }
    public string RequestType { get; set; } = string.Empty; // Company, Pharmacy
    public string RequestStatus { get; set; } = "Pending";
    
    public string? UserId { get; set; }
    [Required] public string RequesterName { get; set; } = string.Empty;
    [Required] public string RequesterEmail { get; set; } = string.Empty;
    [Required] public string RequesterPhone { get; set; } = string.Empty;
    public string? RequesterPosition { get; set; }
    
    // Company details
    public string? CompanyNameAr { get; set; }
    public string? CommercialRegister { get; set; }
    public string? TaxNumber { get; set; }
    public string? CompanyCountryAr { get; set; }
    public string? CompanyCityAr { get; set; }
    public string? CompanyAddressAr { get; set; }
    public string? CompanyPhone { get; set; }
    public string? CompanyEmail { get; set; }
    public string? CompanyWebsite { get; set; }
    public string? CompanyDescription { get; set; }
    
    // Pharmacy details
    public string? PharmacyNameAr { get; set; }
    public string? PharmacyLicense { get; set; }
    public string? PharmacyCountryAr { get; set; }
    public string? PharmacyCityAr { get; set; }
    public string? PharmacyDistrictAr { get; set; }
    public string? PharmacyAddressAr { get; set; }
    public string? PharmacyPhone { get; set; }
    public string? PharmacyEmail { get; set; }
    
    // Documents
    public string? LicenseDocument { get; set; }
    public string? CommercialRegisterDocument { get; set; }
    public string? TaxCardDocument { get; set; }
    public string? OtherDocuments { get; set; } // JSON
    
    public int? SelectedPlanId { get; set; }
    public string? SelectedPlanName { get; set; }
    public decimal? SelectedPlanPrice { get; set; }
    public string? SelectedPlanPeriod { get; set; }
    
    public string? Notes { get; set; }
    public string? PreferredContactMethod { get; set; }
    
    // Admin Review
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ApprovalNotes { get; set; }
    public string? RejectionReason { get; set; }
    
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
}
