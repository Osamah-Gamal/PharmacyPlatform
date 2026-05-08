using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class ProhibitedDrugLog
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string AttemptedDrugNameAr { get; set; } = string.Empty;
    
    public string? ScientificNameAr { get; set; }
    
    [Required]
    public string AttemptedByUserId { get; set; } = string.Empty;
    
    public int? PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
    
    [Required]
    public string ActionTaken { get; set; } = "Blocked"; // Blocked, Allowed, Pending
    
    public string? ReasonAr { get; set; } // e.g., "Matched keyword: Tramadol"
    
    public DateTime AttemptDate { get; set; } = DateTime.Now;
    
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
