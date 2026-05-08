namespace PharmacySystem.Domain.Entities;

public class DrugPriceHistory
{
    public int Id { get; set; }
    public int DrugId { get; set; }
    public Drug? Drug { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.Now;
    public string ChangedBy { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
