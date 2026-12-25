namespace Car_House.DTOs;

public class SavedPaymentMethodDto
{
    public Guid Id { get; set; }
    public string CardBrand { get; set; } = string.Empty;
    public string Last4 { get; set; } = string.Empty;
    public string MaskedCardNumber { get; set; } = string.Empty;
    public string CardholderName { get; set; } = string.Empty;
    public byte ExpiryMonth { get; set; }
    public short ExpiryYear { get; set; }
    public string ExpiryFormatted { get; set; } = string.Empty;
    public bool IsExpired { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
