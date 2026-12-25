using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(CustomerId))]
public class SavedPaymentMethod
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty(nameof(Customer.SavedPaymentMethods))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Customer Customer { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string ProviderName { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string ProviderPaymentMethodToken { get; set; } = string.Empty; // Gateway vault token (never store raw PAN or CVV)

    [Required]
    [MaxLength(30)]
    public string CardBrand { get; set; } = string.Empty; // e.g., Visa, Mastercard, Meeza

    [Required]
    [MaxLength(4)]
    public string Last4 { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string CardholderName { get; set; } = string.Empty;

    [Range(1, 12)]
    public byte ExpiryMonth { get; set; }

    public short ExpiryYear { get; set; }

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? DeactivatedAtUtc { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
