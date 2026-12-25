using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class UpdatePaymentMethodDto
{
    [Required]
    [MaxLength(120)]
    public string CardholderName { get; set; } = string.Empty;

    // Accepts either "MM/YY" / "MM/YYYY" string OR numeric ExpiryMonth + ExpiryYear
    [MaxLength(7)]
    public string? ExpiryDate { get; set; }

    public byte? ExpiryMonth { get; set; }
    public short? ExpiryYear { get; set; }

    public bool? SetAsDefault { get; set; }
}
