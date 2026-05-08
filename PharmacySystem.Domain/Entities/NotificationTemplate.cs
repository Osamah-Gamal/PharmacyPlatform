using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class NotificationTemplate
{
    public int Id { get; set; }
    [Required] public string TemplateName { get; set; } = string.Empty;
    public string? Subject { get; set; }
    [Required] public string Body { get; set; } = string.Empty;
    public string? TemplateType { get; set; }
    public string? Variables { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
}
