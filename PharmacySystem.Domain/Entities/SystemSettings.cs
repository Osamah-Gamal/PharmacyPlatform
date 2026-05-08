using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class SystemSettings
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string SystemName { get; set; } = "نظام الصيدليات الموحد";
    
    public string? LogoPath { get; set; }
    public string? SystemDescriptionAr { get; set; }
    
    [StringLength(100)]
    public string? ContactEmail { get; set; }
    
    [StringLength(50)]
    public string? ContactPhone { get; set; }
    
    public string? AboutUsTextAr { get; set; }
    public string? VisionAr { get; set; }
    public string? MissionAr { get; set; }
    public string? ValuesAr { get; set; }
    public string? TermsAndConditionsAr { get; set; }
    
    // Contact Info & Social
    [StringLength(500)]
    public string? AddressAr { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? SupportHours { get; set; }
    
    // Prohibited Drugs Configuration
    public bool EnableAiProhibitedCheck { get; set; } = true;
    public string? ProhibitedKeywords { get; set; } // Comma separated keywords
    
    // Control which managers can add drugs that are flagged as forbidden
    public bool AllowPharmacyManagerForbiddenDrugAdd { get; set; } = true;
    public bool AllowCompanyManagerForbiddenDrugAdd { get; set; } = true;
    public bool AllowManagerOverrideRequest { get; set; } = true;
    
    public DateTime LastUpdatedAt { get; set; } = DateTime.Now;
    public string? LastUpdatedBy { get; set; }
}
