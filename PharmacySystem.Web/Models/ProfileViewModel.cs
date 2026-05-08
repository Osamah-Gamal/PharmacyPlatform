using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Web.Models;

public class ProfileViewModel
{
    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    [Display(Name = "الاسم الكامل")]
    public string FullNameAr { get; set; } = string.Empty;

    [Display(Name = "National ID")]
    public string? NationalId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "العنوان")]
    public string? AddressAr { get; set; }
    [Display(Name = "المدينة")]
    public string? CityAr { get; set; }
    [Display(Name = "الدولة")]
    public string? CountryAr { get; set; }

    [Display(Name = "Preferred Language")]
    public string PreferredLanguage { get; set; } = "ar";

    public string? ProfilePicture { get; set; }

    public Microsoft.AspNetCore.Http.IFormFile? ProfileImage { get; set; }
}
