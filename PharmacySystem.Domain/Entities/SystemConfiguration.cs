using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class SystemConfiguration
{
    public int Id { get; set; }
    [Required] public string ConfigKey { get; set; } = string.Empty;
    [Required] public string ConfigValue { get; set; } = string.Empty;
    public string? DataType { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool IsPublic { get; set; }
    public bool IsEditable { get; set; } = true;
    public string? ValidationRules { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
