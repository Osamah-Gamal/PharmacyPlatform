using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Company
{
    public int Id { get; set; }
    [Display(Name = "اسم الشركة")]
    [Required, MaxLength(200)]
    public string CompanyNameAr { get; set; } = string.Empty;
    [Display(Name = "السجل التجاري")]
    public string? CommercialRegister { get; set; }
    [Display(Name = "الرقم الضريبي")]
    public string? TaxNumber { get; set; }
    [Display(Name = "الدولة")]
    [Required, MaxLength(100)]
    public string CountryAr { get; set; } = string.Empty;
    [Display(Name = "المدينة")]
    public string? CityAr { get; set; }
    [Display(Name = "العنوان")]
    public string? AddressAr { get; set; }
    [Display(Name = "الهاتف")]
    public string? Phone { get; set; }
    [Display(Name = "البريد الإلكتروني")]
    public string? Email { get; set; }
    [Display(Name = "الموقع الإلكتروني")]
    public string? Website { get; set; }
    public string? Logo { get; set; }
    [Display(Name = "الوصف")]
    public string? DescriptionAr { get; set; }
    public string? ShortDescription { get; set; } // For SEO
    
    public TimeSpan? OpeningTime { get; set; }
    public TimeSpan? ClosingTime { get; set; }
    public string? WorkingDays { get; set; } // JSON
    
    [Display(Name = "ContactInfo")]
    public string? ContactInfo { get; set; }
    
    public string? ManagerUserId { get; set; }
    
    // Status
    public bool IsActive { get; set; } 
    public string Status { get; set; } = "Pending";
    public string? StatusReason { get; set; }
    
    // Approval
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectedBy { get; set; }
    public DateTime? RejectedAt { get; set; }
    public string? RejectionReason { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // Navigation
    public CompanyProfile? Profile { get; set; }
    public ICollection<Drug> Drugs { get; set; } = new List<Drug>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<UserProfile> Users { get; set; } = new List<UserProfile>();
}
