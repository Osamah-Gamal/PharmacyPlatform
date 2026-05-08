using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class DrugCategory
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم التصنيف مطلوب")]
    public string CategoryNameAr { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? Icon { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<Drug> Drugs { get; set; } = new List<Drug>();
    public ICollection<DrugCategory> SubCategories { get; set; } = new List<DrugCategory>();
}
