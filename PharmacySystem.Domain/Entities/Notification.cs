using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    [Required] public string Title { get; set; } = string.Empty;
    public string? TitleAr { get; set; }
    [Required] public string Message { get; set; } = string.Empty;
    public string? MessageAr { get; set; }
    public string? NotificationType { get; set; }
    public int? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
    
    public bool IsRead { get; set; }
    public bool IsDeleted { get; set; }
    public int Priority { get; set; }
    
    public string? ActionUrl { get; set; }
    public string? ActionText { get; set; }
    public string? ActionTextAr { get; set; }
    
    public string? ImageUrl { get; set; }
    public string? Data { get; set; } // JSON
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ReadAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
