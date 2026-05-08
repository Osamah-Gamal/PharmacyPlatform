namespace PharmacySystem.Domain.Entities;

public class InventoryTransaction
{
    public int Id { get; set; }
    public int InventoryId { get; set; }
    public PharmacyInventory? Inventory { get; set; }
    public string? TransactionType { get; set; }
    public int QuantityBefore { get; set; }
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalAmount { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.Now;
    public string PerformedBy { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}
