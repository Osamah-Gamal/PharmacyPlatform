using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Pharmacy
{
    public int Id { get; set; }
    [Display(Name = "اسم الصيدلية")]
    [Required, MaxLength(200)]
    public string PharmacyNameAr { get; set; } = string.Empty;
    [Display(Name = "رقم الترخيص")]
    public string? LicenseNumber { get; set; }
    [Display(Name = "الدولة")]
    [Required, MaxLength(100)]
    public string CountryAr { get; set; } = string.Empty;
    [Display(Name = "المدينة")]
    [Required, MaxLength(100)]
    public string CityAr { get; set; } = string.Empty;
    public string? District { get; set; }
    [Display(Name = "العنوان")]
    [Required, MaxLength(500)]
    public string AddressAr { get; set; } = string.Empty;
    [Display(Name = "الهاتف")]
    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;
    public string? Phone2 { get; set; }
    [Display(Name = "Email")]
    public string? Email { get; set; }
    [Display(Name = "Website")]
    public string? Website { get; set; }
    public string? Logo { get; set; }
    public string? DescriptionAr { get; set; }
    public string? ShortDescription { get; set; } // For SEO
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public TimeSpan? OpeningTime { get; set; }
    public TimeSpan? ClosingTime { get; set; }
    public string? WorkingDays { get; set; } // JSON
    public bool HasDelivery { get; set; }
    public int? DeliveryRadius { get; set; }
    public decimal Rating { get; set; } = 0;
    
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
    public PharmacyProfile? Profile { get; set; }
    public ICollection<PharmacyInventory> Inventories { get; set; } = new List<PharmacyInventory>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<UserProfile> Users { get; set; } = new List<UserProfile>();
    public ICollection<Drug> Drugs { get; set; } = new List<Drug>();
}
