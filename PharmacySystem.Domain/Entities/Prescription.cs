using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Prescription
{
    public int Id { get; set; }
    [Required] public string PrescriptionNumber { get; set; } = string.Empty;
    [Required] public string PatientName { get; set; } = string.Empty;
    public int? PatientAge { get; set; }
    public string? PatientGender { get; set; }
    public string? PatientPhone { get; set; }
    public string? PatientAddress { get; set; }
    
    public string? DoctorName { get; set; }
    public string? DoctorLicense { get; set; }
    public string? DoctorPhone { get; set; }
    public string? HospitalName { get; set; }
    
    public string? Diagnosis { get; set; }
    public DateTime PrescriptionDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    public int? PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public string? FulfilledById { get; set; }
    public DateTime? FulfilledDate { get; set; }
    public decimal? TotalAmount { get; set; }
    
    public string? InsuranceCompany { get; set; }
    public string? InsuranceClaimNumber { get; set; }
    public decimal? InsuranceCoverage { get; set; }
    
    public string Status { get; set; } = "Pending";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }

    public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
}
