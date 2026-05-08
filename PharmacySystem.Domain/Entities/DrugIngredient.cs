using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Domain.Entities;

public class DrugIngredient
{
    public int Id { get; set; }
    public int DrugId { get; set; }
    public Drug? Drug { get; set; }
    [Required] public string IngredientName { get; set; } = string.Empty;
    public string? IngredientNameAr { get; set; }
    public decimal? IngredientStrength { get; set; }
    public string? StrengthUnit { get; set; }
    public bool IsActiveIngredient { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
