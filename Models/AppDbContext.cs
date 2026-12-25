using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Note: Users (AppUser) and Roles (IdentityRole<Guid>) are already inherited from IdentityDbContext.
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<GarageOwner> GarageOwners => Set<GarageOwner>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();

    public DbSet<Garage> Garages => Set<Garage>();
    public DbSet<PricingRule> PricingRules => Set<PricingRule>();
    public DbSet<GarageOperatingHours> GarageOperatingHours => Set<GarageOperatingHours>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<GarageFacility> GarageFacilities => Set<GarageFacility>();
    public DbSet<GarageFloor> GarageFloors => Set<GarageFloor>();
    public DbSet<CustomerFavoriteGarage> CustomerFavoriteGarages => Set<CustomerFavoriteGarage>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ParkingSession> ParkingSessions => Set<ParkingSession>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<SavedPaymentMethod> SavedPaymentMethods => Set<SavedPaymentMethod>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Keys, MaxLength, ForeignKeys, InverseProperties, DeleteBehavior, and basic Indexes
        // are configured via Data Annotations directly on the model classes.
        // Only SQL Server filtered indexes (WHERE ... IS NOT NULL) remain here because
        // EF Core's [Index] attribute does not support SQL filter expressions.

        builder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("UX_Users_NormalizedEmail")
                .IsUnique()
                .HasFilter("[NormalizedEmail] IS NOT NULL");

            entity.HasIndex(u => u.PhoneNumber)
                .HasDatabaseName("UX_Users_PhoneNumber")
                .IsUnique()
                .HasFilter("[PhoneNumber] IS NOT NULL");
        });

        builder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => new { e.GarageId, e.UserId })
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL AND [Status] IN (1, 2)");

            entity.HasIndex(e => e.InvitationTokenHash)
                .IsUnique()
                .HasFilter("[InvitationTokenHash] IS NOT NULL");

            entity.HasIndex(e => new { e.GarageId, e.InvitedEmail })
                .IsUnique()
                .HasFilter("[Status] = 1 AND [InvitedEmail] IS NOT NULL");

            entity.HasIndex(e => new { e.GarageId, e.InvitedPhone })
                .IsUnique()
                .HasFilter("[Status] = 1 AND [InvitedPhone] IS NOT NULL");
        });

        builder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(v => new { v.CustomerId, v.PlateNormalized })
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            entity.HasIndex(v => v.CustomerId)
                .HasDatabaseName("UX_Vehicles_DefaultPerCustomer")
                .IsUnique()
                .HasFilter("[IsActive] = 1 AND [IsDefault] = 1");
        });

        builder.Entity<PricingRule>(entity =>
        {
            entity.HasIndex(p => p.GarageId)
                .HasDatabaseName("UX_PricingRules_ActivePerGarage")
                .IsUnique()
                .HasFilter("[IsActive] = 1");
        });

        builder.Entity<ParkingSession>(entity =>
        {
            entity.HasIndex(ps => ps.ReservationId)
                .HasDatabaseName("UX_ParkingSessions_OnePerReservation")
                .IsUnique()
                .HasFilter("[ReservationId] IS NOT NULL");

            entity.HasIndex(ps => new { ps.GarageId, ps.PlateNormalized })
                .IsUnique()
                .HasFilter("[ActualExitUtc] IS NULL AND [PlateNormalized] IS NOT NULL");
        });

        builder.Entity<Ticket>(entity =>
        {
            entity.HasIndex(t => new { t.ReservationId, t.Type })
                .IsUnique()
                .HasFilter("[ReservationId] IS NOT NULL AND [Status] IN (1, 2)");

            entity.HasIndex(t => new { t.ParkingSessionId, t.Type })
                .IsUnique()
                .HasFilter("[ParkingSessionId] IS NOT NULL AND [Status] IN (1, 2)");
        });

        builder.Entity<SavedPaymentMethod>(entity =>
        {
            entity.HasIndex(spm => new { spm.CustomerId, spm.ProviderName, spm.ProviderPaymentMethodToken })
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            entity.HasIndex(spm => spm.CustomerId)
                .HasDatabaseName("UX_SavedPaymentMethods_DefaultPerCustomer")
                .IsUnique()
                .HasFilter("[IsActive] = 1 AND [IsDefault] = 1");
        });

        builder.Entity<Payment>(entity =>
        {
            entity.HasIndex(p => new { p.ProviderName, p.ProviderTransactionId, p.Purpose })
                .IsUnique()
                .HasFilter("[ProviderName] IS NOT NULL AND [ProviderTransactionId] IS NOT NULL");
        });
    }
}
