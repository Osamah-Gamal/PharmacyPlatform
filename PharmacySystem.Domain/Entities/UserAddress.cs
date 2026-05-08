namespace PharmacySystem.Domain.Entities;

public class UserAddress
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public UserProfile? User { get; set; }
    public string? AddressType { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Street { get; set; }
    public string? BuildingNumber { get; set; }
    public string? ApartmentNumber { get; set; }
    public string? Landmark { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
