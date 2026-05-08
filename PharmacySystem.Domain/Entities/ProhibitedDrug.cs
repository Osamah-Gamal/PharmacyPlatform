using System;
using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public enum ProhibitedDrugStatus
{
    Pending,
    Approved,
    Rejected
}

public class ProhibitedDrug
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "اسم الدواء مطلوب")]
    [StringLength(200)]
    public string NameAr { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string? ScientificNameAr { get; set; }
    
    public string? ReasonAr { get; set; }
    
    public bool IsGlobal { get; set; } = true; // If false, might be specific to some region/policy
    
    public ProhibitedDrugStatus Status { get; set; } = ProhibitedDrugStatus.Pending;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedBy { get; set; }
}
