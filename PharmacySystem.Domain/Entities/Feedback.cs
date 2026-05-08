namespace PharmacySystem.Domain.Entities;

public class Feedback
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public UserProfile? User { get; set; }
    public int? PharmacyId { get; set; }
    public int? DrugId { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public string? Pros { get; set; }
    public string? Cons { get; set; }
    public string? FeedbackType { get; set; }
    public bool IsApproved { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
