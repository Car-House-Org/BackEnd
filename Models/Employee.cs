using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

public class Employee
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.Employees))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public Guid? UserId { get; set; } // Nullable until invitation is accepted

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(AppUser.GarageAssignments))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser? User { get; set; }

    [MaxLength(256)]
    [EmailAddress]
    public string? InvitedEmail { get; set; }

    [MaxLength(20)]
    public string? InvitedPhone { get; set; }

    [MaxLength(128)]
    public string? InvitationTokenHash { get; set; }

    public DateTime? InvitationExpiresAtUtc { get; set; }

    [Required]
    public Guid InvitedByUserId { get; set; }

    [ForeignKey(nameof(InvitedByUserId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser InvitedByUser { get; set; } = null!;

    [MaxLength(255)]
    public string? JobDescription { get; set; }

    public EmployeeAssignmentStatus Status { get; set; } = EmployeeAssignmentStatus.Invited;
    public EmployeePermissions Permissions { get; set; } = EmployeePermissions.None; // Bitmask flags (D-03)

    public DateTime InvitedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}
