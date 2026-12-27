using Car_House.Models.Enums;

namespace Car_House.DTOs;

public class VehicleDto
{
    public Guid Id { get; set; }
    public string PlateNormalized { get; set; } = string.Empty;
    public string PlateDisplay { get; set; } = string.Empty;
    public string? Make { get; set; }
    public string? Model { get; set; }
    public string? Color { get; set; }
    public VehicleBodyType BodyType { get; set; }
    public string BodyTypeName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
