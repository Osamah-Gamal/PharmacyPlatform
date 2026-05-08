using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class AuditLog
{
    public long Id { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }
    public int? UserType { get; set; }
    
    [Required] public string Action { get; set; } = string.Empty;
    public string? ActionGroup { get; set; }
    
    [Required] public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? ChangedColumns { get; set; }
    
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestUrl { get; set; }
    public string? HttpMethod { get; set; }
    
    public int? ExecutionTime { get; set; }
    public string? Status { get; set; }
    public string? ErrorMessage { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
