using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Manufacturer
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "اسم المصنع مطلوب")]
    public string NameAr { get; set; } = string.Empty;
    
    [Display(Name = "الدولة")]
    public string? CountryAr { get; set; }
    public string? DescriptionAr { get; set; }
    
    [Display(Name = "Email")]
    public string? Email { get; set; }
    
    [Display(Name = "Phone")]
    public string? Phone { get; set; }
    
    [Display(Name = "Website")]
    public string? Website { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    
    // Navigation
    public ICollection<Drug> Drugs { get; set; } = new List<Drug>();
}
