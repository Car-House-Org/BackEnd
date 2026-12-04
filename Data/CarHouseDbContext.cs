using Car_House.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace Car_House.Data
{
    public class CarHouseDbContext : DbContext
    {
        public CarHouseDbContext(DbContextOptions<CarHouseDbContext> options) : base(options) { }
        public DbSet<Garage> Garages => Set<Garage>();
        public DbSet<Facility> Facilities => Set<Facility>();
        public DbSet<FacilitiesInGarage> FacilitiesInGarages => Set<FacilitiesInGarage>();
        public DbSet<GarageFloor> GarageFloors => Set<GarageFloor>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<ParkingSession> ParkingSessions => Set<ParkingSession>();
        public DbSet<ParkingSessionSnapshot> ParkingSessionSnapshots => Set<ParkingSessionSnapshot>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<GarageStaff> GarageStaffs => Set<GarageStaff>();
        public DbSet<AIAlert> AIAlerts => Set<AIAlert>();
        public DbSet<VehicleBanned> VehicleBans => Set<VehicleBanned>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();
        public DbSet<UserReview> UserReviews => Set<UserReview>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            var cascadeTables = new[]
            {
                "GarageFloor",
                "FacilitiesInGarage",
                "UserFavorite",
                "UserReview",
                "ParkingSessionSnapshot"
            };

            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            {
                if (cascadeTables.Contains(fk.DeclaringEntityType.ClrType.Name))
                {
                    fk.DeleteBehavior = DeleteBehavior.Cascade;
                }
            }
            modelBuilder.Entity<Garage>(e =>
            {
                e.Property(g => g.GarageName).HasMaxLength(100);
                e.Property(g => g.GaragePhoto).HasMaxLength(2048);
                e.Property(g => g.Latitude).HasPrecision(9, 6);
                e.Property(g => g.Longitude).HasPrecision(9, 6);
                e.Property(g => g.HourlyRate).HasPrecision(8, 2);
                e.Property(g => g.PartialHourRate).HasPrecision(8, 2);
                e.Property(g => g.DailyRate).HasPrecision(8, 2);
                e.Property(g => g.DepositAmount).HasPrecision(8, 2);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Garage_AppCapacity", "[AppCapacity] >= 0");
                    t.HasCheckConstraint("CK_Garage_HourlyRate", "[HourlyRate] >= 0");
                    t.HasCheckConstraint("CK_Garage_Deposit", "[DepositAmount] >= 0");
                    t.HasCheckConstraint("CK_Garage_PartialRate", "[PartialHourRate] >= 0 AND [PartialHourRate] <= [HourlyRate]");
                    t.HasCheckConstraint("CK_Garage_DailyRate", "[DailyRate] >= [HourlyRate]");
                });
            });
            modelBuilder.Entity<GarageFloor>()
                .HasKey(f => new { f.FloorNumber, f.GarageId });

            modelBuilder.Entity<FacilitiesInGarage>()
            .HasKey(x => new { x.FacilityId, x.GarageId });

            modelBuilder.Entity<UserFavorite>()
                .HasKey(x => new { x.CustomerID, x.GarageID });

            modelBuilder.Entity<UserReview>()
                .HasKey(x => new { x.CustomerID, x.GarageID });
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Customer)
                .WithMany(c => c.Vehicles)
                .HasForeignKey(v => v.userId);

            modelBuilder.Entity<ParkingSession>()
                .HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => s.UserID);

            modelBuilder.Entity<VehicleBanned>()
                .HasOne(b => b.BannedByStaff)
                .WithMany()
                .HasForeignKey(b => b.BannedBy);

            modelBuilder.Entity<ParkingSession>()
                .HasOne<GarageFloor>()
                .WithMany()
                .HasForeignKey(s => new { s.FloorNumber, s.GarageID })
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParkingSession>()
                .HasOne<GarageFloor>()
                .WithMany()
                .HasForeignKey(s => new { s.RequestedFloor, s.GarageID })
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>(e =>
            {
                e.Property(c => c.FirstName).HasMaxLength(50);
                e.Property(c => c.LastName).HasMaxLength(50);
                e.Property(c => c.Role).HasMaxLength(7);
                e.Property(c => c.Email).HasMaxLength(100);
                e.Property(c => c.PasswordHash).HasMaxLength(128);
                e.Property(c => c.Phone).HasMaxLength(20);

                e.HasIndex(c => c.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
                e.HasIndex(c => c.Phone).IsUnique().HasFilter("[Phone] IS NOT NULL");

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Customer_Role", "[Role] IN ('User','Guest')");
                    t.HasCheckConstraint("CK_Customer_Pass",
                        "([Role] = 'Guest' AND [PasswordHash] IS NULL) OR ([Role] = 'User' AND [PasswordHash] IS NOT NULL)");
                    t.HasCheckConstraint("CK_Customer_Contact", "[Email] IS NOT NULL OR [Phone] IS NOT NULL");
                });
            });

            modelBuilder.Entity<Vehicle>(e =>
            {
                e.Property(v => v.LicensePlate).HasMaxLength(15);
                e.Property(v => v.Model).HasMaxLength(30);
                e.Property(v => v.Color).HasMaxLength(20);
                e.HasIndex(v => v.LicensePlate).IsUnique();
            });

            modelBuilder.Entity<GarageStaff>(e =>
            {
                e.Property(s => s.FirstName).HasMaxLength(50);
                e.Property(s => s.LastName).HasMaxLength(50);
                e.Property(s => s.Email).HasMaxLength(100);
                e.Property(s => s.PasswordHash).HasMaxLength(128);
                e.Property(s => s.JobDescription).HasMaxLength(255);
                e.HasIndex(s => s.Email).IsUnique();
            });

            modelBuilder.Entity<Facility>(e =>
            {
                e.Property(f => f.FacilityName).HasMaxLength(30);
                e.HasIndex(f => f.FacilityName).IsUnique();
            });

            modelBuilder.Entity<GarageFloor>()
                .ToTable(t => t.HasCheckConstraint("CK_Floor_Capacity", "[FloorCapacity] > 0"));

            modelBuilder.Entity<UserReview>(e =>
            {
                e.Property(r => r.Comment).HasMaxLength(2500);
                e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
            });

            modelBuilder.Entity<ParkingSession>(e =>
            {
                e.Property(s => s.Status).HasMaxLength(12);
                e.Property(s => s.Type).HasMaxLength(15);
                e.Property(s => s.TotalFee).HasPrecision(8, 2);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Session_Status",
                        "[Status] IN ('Booked','Active','Completed','Cancelled','No Show')");
                    t.HasCheckConstraint("CK_Session_Type", "[Type] IN ('WalkIn','Reserved')");
                    t.HasCheckConstraint("CK_Session_Extension",
                        "[ExtensionMinutes] IN (10, 30, 45)");
                    t.HasCheckConstraint("CK_Session_Duration", "[ReservedDuration] > 0");
                    t.HasCheckConstraint("CK_Session_Fee", "[TotalFee] >= 0");
                    t.HasCheckConstraint("CK_Session_ExitTime",
                        "[ExitTime] IS NULL OR [EnterTime] IS NULL OR [ExitTime] > [EnterTime]");
                });
            });

            modelBuilder.Entity<ParkingSessionSnapshot>(e =>
            {
                e.Property(s => s.ReservedHourlyRate).HasPrecision(8, 2);
                e.Property(s => s.ReservedPartialHourRate).HasPrecision(8, 2);
                e.Property(s => s.ReservedDailyRate).HasPrecision(8, 2);
                e.Property(s => s.ReservedDepositAmount).HasPrecision(8, 2);
                e.HasIndex(s => s.SessionID).IsUnique();
            });

            modelBuilder.Entity<Payment>(e =>
            {
                e.Property(p => p.Amount).HasPrecision(8, 2);
                e.Property(p => p.Status).HasMaxLength(10);
                e.Property(p => p.Type).HasMaxLength(10);
                e.Property(p => p.Purpose).HasMaxLength(10);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Payment_Amount", "[Amount] >= 0");
                    t.HasCheckConstraint("CK_Payment_Status",
                        "[Status] IN ('Pending','Success','Failed','TimedOut','Refunded')");
                    t.HasCheckConstraint("CK_Payment_Type", "[Type] IN ('Cash','Visa')");
                    t.HasCheckConstraint("CK_Payment_Purpose", "[Purpose] IN ('Deposit','Final')");
                });
            });

            modelBuilder.Entity<AIAlert>(e =>
            {
                e.Property(a => a.AlertType).HasMaxLength(30);
                e.Property(a => a.AlertMessage).HasMaxLength(255);
                e.Property(a => a.LicensePlate).HasMaxLength(15);
                e.Property(a => a.Confidence).HasPrecision(4, 3);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Alert_Type",
                        "[AlertType] IN ('Banned vehicle','Unregistered vehicle','Incorrect parking','Low-confidence plate')");
                    t.HasCheckConstraint("CK_Alert_Confidence", "[Confidence] >= 0 AND [Confidence] <= 1");
                });
            });

            modelBuilder.Entity<VehicleBanned>(e =>
            {
                e.Property(b => b.BanReason).HasMaxLength(255);
                e.Property(b => b.Status).HasMaxLength(10);
                e.Property(b => b.LicensePlate).HasMaxLength(15);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Ban_Status", "[Status] IN ('In Review','Active','Lifted')");
                    t.HasCheckConstraint("CK_Ban_Vehicle", "[VehicleID] IS NOT NULL OR [LicensePlate] IS NOT NULL");
                });
            });

            modelBuilder.Entity<AuditLog>(e =>
            {
                e.Property(a => a.ActorType).HasMaxLength(6);
                e.ToTable(t => t.HasCheckConstraint("CK_Audit_Actor",
                    "([ActorType] = 'Staff' AND [StaffID] IS NOT NULL) OR ([ActorType] = 'System' AND [StaffID] IS NULL)"));
            });

            modelBuilder.Entity<AIAlert>().HasKey(a => a.AlertId);
            modelBuilder.Entity<ParkingSession>().HasKey(s => s.SessionID);
            modelBuilder.Entity<ParkingSessionSnapshot>().HasKey(s => s.SnapshotID);
            modelBuilder.Entity<GarageStaff>().HasKey(s => s.StaffId);
            modelBuilder.Entity<Facility>().HasKey(f => f.FacilityId);
            modelBuilder.Entity<VehicleBanned>().HasKey(b => b.BanID);
            modelBuilder.Entity<AuditLog>().HasKey(l => l.LogID);
        }


    }
}
