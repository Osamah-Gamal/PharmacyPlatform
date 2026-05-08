using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class DrugInteraction
{
    public int Id { get; set; }
    public int DrugId1 { get; set; }
    public Drug? Drug1 { get; set; }
    public int DrugId2 { get; set; }
    public Drug? Drug2 { get; set; }
    public string? SeverityLevel { get; set; }
    [Required] public string Description { get; set; } = string.Empty;
    public string? Mechanism { get; set; }
    public string? ManagementStrategy { get; set; }
    public string? References { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
