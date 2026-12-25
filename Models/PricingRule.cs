using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

public class PricingRule
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.PricingRules))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    [Precision(10, 2)]
    public decimal HourlyRate { get; set; }

    public BillingMode BillingMode { get; set; } = BillingMode.HourlyRoundedUp;

    [Precision(10, 2)]
    public decimal? PartialHourRate { get; set; }

    [Precision(10, 2)]
    public decimal? DailyMaxRate { get; set; }

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    public DepositType DepositType { get; set; } = DepositType.FixedAmount;

    [Precision(10, 2)]
    public decimal DepositValue { get; set; }

    // Cancellation policy (drives "Free cancellation available. Your deposit will be refunded...")
    public int FreeCancellationWindowMinutes { get; set; } = 60; // Minutes before ScheduledStartUtc; 0 = free anytime before start

    [Precision(5, 2)]
    public decimal LateCancellationFeePercent { get; set; } // 0..100% fee when cancelled inside the cutoff window

    public bool IsActive { get; set; } = true;
    public DateTime EffectiveFromUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EffectiveToUtc { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
}
