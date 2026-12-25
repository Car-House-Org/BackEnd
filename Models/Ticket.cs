using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(TokenHash), IsUnique = true)]
public class Ticket
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(128)]
    public string TokenHash { get; set; } = string.Empty; // SHA-256 of opaque QR token; raw token is never stored

    public int TokenVersion { get; set; } = 1;

    public Guid? ReplacedByTicketId { get; set; }

    [ForeignKey(nameof(ReplacedByTicketId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Ticket? ReplacedByTicket { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.Tickets))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public Guid? ReservationId { get; set; }

    [ForeignKey(nameof(ReservationId))]
    [InverseProperty(nameof(Models.Reservation.Tickets))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Reservation? Reservation { get; set; }

    public Guid? ParkingSessionId { get; set; }

    [ForeignKey(nameof(ParkingSessionId))]
    [InverseProperty(nameof(Models.ParkingSession.Tickets))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ParkingSession? ParkingSession { get; set; }

    public TicketType Type { get; set; } = TicketType.EntryPass;
    public TicketStatus Status { get; set; } = TicketStatus.Active;

    public DateTime IssuedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public DateTime? LastValidatedAtUtc { get; set; }
}
