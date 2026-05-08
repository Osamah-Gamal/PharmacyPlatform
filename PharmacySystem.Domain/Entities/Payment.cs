using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    [Required] public string PaymentNumber { get; set; } = string.Empty;
    public string? InvoiceNumber { get; set; }
    
    public int SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }
    public string SubscriberType { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public int? PharmacyId { get; set; }
    
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public string PaymentMethod { get; set; } = "Mada";
    public string PaymentStatus { get; set; } = "Pending";
    public string? TransactionId { get; set; }
    
    public decimal Amount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "SAR";
    
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public string PeriodType { get; set; } = string.Empty;
    
    public string? ReceiptUrl { get; set; }
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
