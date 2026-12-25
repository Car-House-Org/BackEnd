using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class AddPaymentMethodDto
{
    // Supports either gateway-tokenized payloads OR direct card form input (which is tokenized & masked in memory; raw PAN/CVV are never stored)
    [MaxLength(50)]
    public string? ProviderName { get; set; }

    [MaxLength(256)]
    public string? ProviderPaymentMethodToken { get; set; }

    [MaxLength(25)]
    public string? CardNumber { get; set; }

    [MaxLength(30)]
    public string? CardBrand { get; set; }

    [MaxLength(4)]
    public string? Last4 { get; set; }

    [Required]
    [MaxLength(120)]
    public string CardholderName { get; set; } = string.Empty;

    // Accepts either "MM/YY" / "MM/YYYY" string OR numeric ExpiryMonth + ExpiryYear
    [MaxLength(7)]
    public string? ExpiryDate { get; set; }

    public byte? ExpiryMonth { get; set; }
    public short? ExpiryYear { get; set; }

    public bool SetAsDefault { get; set; }
}
