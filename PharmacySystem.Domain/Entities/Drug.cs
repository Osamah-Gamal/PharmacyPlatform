using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Drug
{
    public int Id { get; set; }
    public string? DrugCode { get; set; }
    
    [Required(ErrorMessage = "الاسم التجاري مطلوب")]
    public string TradeNameAr { get; set; } = string.Empty;
    
    public string TradeName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "الاسم العلمي مطلوب")]
    public string ScientificNameAr { get; set; } = string.Empty;
    
    public string ScientificName { get; set; } = string.Empty;
    
    public string? DescriptionAr { get; set; }
    
    public int? CategoryId { get; set; }
    public DrugCategory? Category { get; set; }
    
    // Details
    public string? DrugFormAr { get; set; }
    public string? Strength { get; set; }
    public string? StrengthUnit { get; set; }
    public string? DosageForm { get; set; }
    public string? AdministrationRoute { get; set; }
    
    // Classification
    public bool RequiresPrescription { get; set; } = true;
    public bool IsControlledSubstance { get; set; }
    public int? ControlledSubstanceSchedule { get; set; }
    public bool RequiresSpecialApproval { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsForbidden { get; set; }
    
    // Medical
    public string? IndicationsAr { get; set; }
    public string? ContraindicationsAr { get; set; }
    public string? SideEffectsAr { get; set; }
    public string? WarningsAr { get; set; }
    public string? StorageConditionsAr { get; set; }
    
    // Manufacturing
    public int? ManufacturerId { get; set; }
    public Manufacturer? Manufacturer { get; set; }
    public int? SupplierId { get; set; }
    
    // Reg
    public string? RegistrationNumber { get; set; }
    public DateTime? RegistrationDate { get; set; }
    public string? RegistrationCountry { get; set; }
    
    public DateTime ProductionDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public decimal Price { get; set; }
    public string? Currency { get; set; } = "SAR";
    public decimal DiscountPercentage { get; set; }
    public string? BatchNumber { get; set; }
    
    public string? MainImage { get; set; }
    public string? AdditionalImages { get; set; } // JSON
    
    // Ownership
    public int? PharmacyId { get; set; } // For pharmacy-specific drugs
    public Pharmacy? Pharmacy { get; set; }
    public int? CompanyId { get; set; } // For company-specific drugs
    public Company? Company { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<DrugIngredient> DrugIngredients { get; set; } = new List<DrugIngredient>();
    public ICollection<DrugAlternative> Alternatives { get; set; } = new List<DrugAlternative>();
    public ICollection<PharmacyInventory> Inventories { get; set; } = new List<PharmacyInventory>();
}
