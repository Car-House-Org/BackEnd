using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Car_House.Models.Enums;

namespace Car_House.DTOs;

public class UpdateVehicleDto
{
    [Required]
    [MaxLength(32)]
    public string PlateNumber { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Make { get; set; }

    [MaxLength(120)]
    public string? Model { get; set; }

    [MaxLength(40)]
    public string? Color { get; set; }

    // Accepts either numeric enum (1..7) or string name (e.g., "Sedan", "Suv")
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VehicleBodyType? BodyType { get; set; }

    public bool? SetAsDefault { get; set; }
}
