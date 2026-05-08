using System;
using PharmacySystem.Domain.Enums;

namespace PharmacySystem.Domain.Entities;

public class UserRating
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public int EntityId { get; set; }
    public int Score { get; set; } // 1 to 5
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public UserProfile? UserProfile { get; set; }
}
