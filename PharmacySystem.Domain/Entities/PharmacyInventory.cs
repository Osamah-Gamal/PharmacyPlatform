namespace PharmacySystem.Domain.Entities;

public enum StockStatus
{
    InStock = 0,
    LowStock = 1,
    OutOfStock = 2,
    Expired = 3
}

public class PharmacyInventory
{
    public int Id { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public int DrugId { get; set; }
    public Drug? Drug { get; set; }
    public string? BatchNumber { get; set; }
    public int Quantity { get; set; }
    
    public int MinimumStockLevel { get; set; } = 10;
    public int MaximumStockLevel { get; set; } = 1000;
    public int ReorderLevel { get; set; } = 20;
    
    public decimal? PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal DiscountPercentage { get; set; }
    
    public string? LocationInPharmacy { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime ReceivedDate { get; set; } = DateTime.Now;
    
    public StockStatus Status { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
}
