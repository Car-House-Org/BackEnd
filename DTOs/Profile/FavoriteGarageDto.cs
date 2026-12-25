namespace Car_House.DTOs;

public class FavoriteGarageDto
{
    public Guid GarageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? PhotoUrl { get; set; }

    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public double? DistanceKm { get; set; }

    public decimal? AverageRating { get; set; }
    public int ReviewCount { get; set; }

    public int AvailableSpots { get; set; }
    public int TotalCapacity { get; set; }
    public bool IsFull { get; set; }
    public bool IsOpen { get; set; }

    public decimal? HourlyRate { get; set; }
    public string Currency { get; set; } = "EGP";

    public DateTime FavoritedAtUtc { get; set; }
}
