using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class ScheduledReport
{
    public int Id { get; set; }
    [Required] public string ReportName { get; set; } = string.Empty;
    public string? ReportType { get; set; }
    public string? ReportFormat { get; set; }
    public string? Parameters { get; set; }
    public string? ScheduleType { get; set; }
    public string? ScheduleValue { get; set; }
    public string? Recipients { get; set; }
    public DateTime? LastRunAt { get; set; }
    public DateTime? NextRunAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
}
