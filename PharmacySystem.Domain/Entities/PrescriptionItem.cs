using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class PrescriptionItem
{
    public int Id { get; set; }
    public int PrescriptionId { get; set; }
    public Prescription? Prescription { get; set; }
    public int DrugId { get; set; }
    public Drug? Drug { get; set; }
    public string? DrugName { get; set; }
    [Required] public string Dosage { get; set; } = string.Empty;
    [Required] public string Frequency { get; set; } = string.Empty;
    public string? Duration { get; set; }
    public int Quantity { get; set; }
    public int DispensedQuantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalPrice { get; set; }
    public string? Instructions { get; set; }
    public string? Notes { get; set; }
}
