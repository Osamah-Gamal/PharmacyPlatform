using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "RequiredField")]
    [EmailAddress(ErrorMessage = "InvalidEmail")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "RequiredField")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "RememberMe")]
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "بريد إلكتروني غير صالح")]
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "الاسم بالكامل (بالعربي) مطلوب")]
    [Display(Name = "الاسم الكامل (بالعربي)")]
    public string FullNameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهوية الوطنية مطلوب")]
    [Display(Name = "رقم الهوية الوطنية")]
    public string NationalId { get; set; } = string.Empty;

    [Required(ErrorMessage = "الجنس مطلوب")]
    [Display(Name = "الجنس")]
    public string Gender { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [Phone(ErrorMessage = "رقم هاتف غير صالح")]
    [Display(Name = "رقم الهاتف")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ الميلاد مطلوب")]
    [DataType(DataType.Date)]
    [Display(Name = "تاريخ الميلاد")]
    public DateTime BirthDate { get; set; }

    [Required(ErrorMessage = "الدولة مطلوبة")]
    [Display(Name = "الدولة")]
    public string CountryAr { get; set; } = "اليمن";

    [Required(ErrorMessage = "المدينة مطلوبة")]
    [Display(Name = "المدينة")]
    public string CityAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "العنوان مطلوب")]
    [Display(Name = "العنوان بالتفصيل")]
    public string AddressAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [StringLength(100, ErrorMessage = "يجب أن تكون 8 أحرف على الأقل", MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "كلمة المرور")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "تأكيد كلمة المرور")]
    [Compare("Password", ErrorMessage = "كلمات المرور غير متطابقة")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "بريد إلكتروني غير صالح")]
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
    [StringLength(100, ErrorMessage = "يجب أن تكون 8 أحرف على الأقل", MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "كلمات المرور غير متطابقة")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "حقل مطلوب")]
    [DataType(DataType.Password)]
    [Display(Name = "كلمة المرور الحالية")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقل مطلوب")]
    [StringLength(100, ErrorMessage = "كلمة المرور يجب أن تكون 8 أحرف على الأقل", MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "كلمة المرور الجديدة")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "تأكيد كلمة المرور الجديدة")]
    [Compare("NewPassword", ErrorMessage = "كلمات المرور غير متطابقة")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
