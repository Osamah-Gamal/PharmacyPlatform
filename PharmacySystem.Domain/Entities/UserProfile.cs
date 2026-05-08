using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public enum UserType
{
    Admin = 1,
    CompanyManager = 2,
    PharmacyManager = 3,
    PublicUser = 4
}

public class UserProfile
{
    [Key] public string UserId { get; set; } = string.Empty;
    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    public string FullNameAr { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? ProfilePicture { get; set; }
    
    public string? ProfessionalLicense { get; set; }
    public string? Qualification { get; set; }
    public string? Specialization { get; set; }
    public int? ExperienceYears { get; set; }
    
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
    public int? PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    
    public UserType UserType { get; set; }
    
    public string? PhoneNumber { get; set; }
    public string? AlternatePhone { get; set; }
    public string? AddressAr { get; set; }
    public string? CityAr { get; set; }
    public string? CountryAr { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; }
    public string? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }
    
    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIP { get; set; }
    public bool TwoFactorEnabled { get; set; }
    
    public bool ReceiveNotifications { get; set; } = true;
    public string PreferredLanguage { get; set; } = "ar";
    public string? NotificationSettings { get; set; } // JSON
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
}
