namespace PharmacySystem.Domain.Entities;

public class DrugAlternative
{
    public int Id { get; set; }
    public int DrugId { get; set; }
    public Drug? Drug { get; set; }
    public int AlternativeDrugId { get; set; }
    public Drug? AlternativeDrug { get; set; }
    public string? AlternativeType { get; set; }
    public string? Condition { get; set; }
    public int Priority { get; set; } = 0;
    public bool IsChildRestricted { get; set; }
    public bool IsPregnancyRestricted { get; set; }
    public string? AllergyWarnings { get; set; }
    public bool InPharmacyOnly { get; set; }
    public decimal? SimilarityScore { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
}
