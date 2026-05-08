using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class ForbiddenIngredient
{
    public int Id { get; set; }
    [Required] public string IngredientName { get; set; } = string.Empty;
    public string? IngredientNameAr { get; set; }
    public string? ScientificNameAr { get; set; }
    public string? IngredientType { get; set; }
    public int? ClassificationLevel { get; set; }
    [Required] public string Reason { get; set; } = string.Empty;
    public string? ReasonAr { get; set; }
    public string? HealthRisks { get; set; }
    public string? HealthRisksAr { get; set; }
    public string? LegalPenalties { get; set; }
    public string? LegalPenaltiesAr { get; set; }
    public bool CountrySpecific { get; set; }
    public string? ApplicableCountries { get; set; }
    public bool IsInternational { get; set; } = true;
    public string? SourceReference { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

