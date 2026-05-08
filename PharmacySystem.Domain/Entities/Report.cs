using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Report
{
    public int Id { get; set; }
    [Required] public string ReportName { get; set; } = string.Empty;
    public string? ReportType { get; set; }
    public string? ReportFormat { get; set; }
    public string? Parameters { get; set; }
    public string GeneratedBy { get; set; } = string.Empty;
    public UserProfile? Generator { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
    public string? FilePath { get; set; }
    public int? FileSize { get; set; }
    public string? Status { get; set; }
    public string? ErrorMessage { get; set; }
    public int? ScheduleId { get; set; }
    public string? Notes { get; set; }
}
