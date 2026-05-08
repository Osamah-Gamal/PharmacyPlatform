using System;
using PharmacySystem.Domain.Enums;

namespace PharmacySystem.Domain.Entities;

public class UserFavorite
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public int EntityId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
