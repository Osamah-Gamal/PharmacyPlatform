using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacySystem.Domain.Entities;

[Table("Currencies")]
public class Currency
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(3)]
    [Display(Name = "رمز العملة")]
    public string CurrencyCode { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    [Display(Name = "رمز العملة")]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "اسم العملة (عربي)")]
    public string CurrencyNameAr { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,4)")]
    [Display(Name = "سعر الصرف")]
    [Range(0.0001, 999999.9999)]
    public decimal ExchangeRate { get; set; }

    [Display(Name = "نشط")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "تاريخ الإنشاء")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "تم الإنشاء بواسطة")]
    public string? CreatedBy { get; set; }

    [Display(Name = "آخر تحديث")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [Display(Name = "تم التحديث بواسطة")]
    public string? UpdatedBy { get; set; }
}