using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    [Required] public string InvoiceNumber { get; set; } = string.Empty;
    public string InvoiceType { get; set; } = "Subscription";
    
    public int SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }
    public int? PaymentId { get; set; }
    public int? CompanyId { get; set; }
    public int? PharmacyId { get; set; }
    
    public string BillingName { get; set; } = string.Empty;
    public string? BillingEmail { get; set; }
    public string? BillingPhone { get; set; }
    public string? BillingAddress { get; set; }
    public string? TaxNumber { get; set; }
    
    public DateTime InvoiceDate { get; set; } = DateTime.Now;
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Unpaid";
    
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TaxRate { get; set; } = 15;
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "SAR";
    
    public string Items { get; set; } = string.Empty; // JSON
    public string? PdfUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
}
