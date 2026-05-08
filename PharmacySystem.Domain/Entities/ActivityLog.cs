namespace PharmacySystem.Domain.Entities;

public class ActivityLog
{
    public long Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public UserProfile? User { get; set; }
    public string? ActivityType { get; set; }
    public string? ActivityTypeAr { get; set; }
    public string? Description { get; set; }
    public string? DescriptionAr { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? DeviceType { get; set; }
    public string? Browser { get; set; }
    public string? OperatingSystem { get; set; }
    public string? Location { get; set; }
    public int? Duration { get; set; }
    public string? Data { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
