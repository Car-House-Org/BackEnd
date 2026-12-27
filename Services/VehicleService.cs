using Car_House.DTOs;
using Car_House.Helpers;
using Car_House.Interfaces;
using Car_House.Models;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Services;

public class VehicleService : IVehicleService
{
    private readonly AppDbContext dbContext;

    public VehicleService(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<VehicleDto>> GetVehiclesAsync(Guid userId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var vehicles = await dbContext.Vehicles
            .AsNoTracking()
            .Where(v => v.CustomerId == customerId && v.IsActive)
            .OrderByDescending(v => v.IsDefault)
            .ThenByDescending(v => v.CreatedAtUtc)
            .ToListAsync();

        return vehicles.Select(MapToDto).ToList();
    }

    public async Task<VehicleDto> GetVehicleByIdAsync(Guid userId, Guid vehicleId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var vehicle = await dbContext.Vehicles
            .AsNoTracking()
            .SingleOrDefaultAsync(v => v.Id == vehicleId && v.CustomerId == customerId && v.IsActive);

        if (vehicle is null)
            throw new KeyNotFoundException("Vehicle not found.");

        return MapToDto(vehicle);
    }

    public async Task<VehicleDto> AddVehicleAsync(Guid userId, AddVehicleDto dto)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var (plateNormalized, plateDisplay) = PlateHelper.Parse(dto.PlateNumber);
        var bodyType = ResolveBodyType(dto.BodyType);

        var duplicatePlate = await dbContext.Vehicles
            .AnyAsync(v => v.CustomerId == customerId
                && v.PlateNormalized == plateNormalized
                && v.IsActive);

        if (duplicatePlate)
            throw new InvalidOperationException("A vehicle with this license plate is already saved to your account.");

        var hasActiveVehicles = await dbContext.Vehicles
            .AnyAsync(v => v.CustomerId == customerId && v.IsActive);

        var shouldBeDefault = dto.SetAsDefault || !hasActiveVehicles;
        var now = DateTime.UtcNow;

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        if (shouldBeDefault)
        {
            await ClearCurrentDefaultAsync(customerId, now);
        }

        var newVehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            PlateNormalized = plateNormalized,
            PlateDisplay = plateDisplay,
            Make = NormalizeOptionalText(dto.Make),
            Model = NormalizeOptionalText(dto.Model),
            Color = NormalizeOptionalText(dto.Color),
            BodyType = bodyType,
            IsDefault = shouldBeDefault,
            IsActive = true,
            CreatedAtUtc = now
        };

        dbContext.Vehicles.Add(newVehicle);
        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();

        return MapToDto(newVehicle);
    }

    public async Task<VehicleDto> UpdateVehicleAsync(Guid userId, Guid vehicleId, UpdateVehicleDto dto)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var vehicle = await dbContext.Vehicles
            .SingleOrDefaultAsync(v => v.Id == vehicleId && v.CustomerId == customerId && v.IsActive);

        if (vehicle is null)
            throw new KeyNotFoundException("Vehicle not found.");

        var (plateNormalized, plateDisplay) = PlateHelper.Parse(dto.PlateNumber);
        var bodyType = ResolveBodyType(dto.BodyType ?? vehicle.BodyType);
        var now = DateTime.UtcNow;

        if (!string.Equals(vehicle.PlateNormalized, plateNormalized, StringComparison.Ordinal))
        {
            var duplicatePlate = await dbContext.Vehicles
                .AnyAsync(v => v.CustomerId == customerId
                    && v.PlateNormalized == plateNormalized
                    && v.IsActive
                    && v.Id != vehicle.Id);

            if (duplicatePlate)
                throw new InvalidOperationException("Another active vehicle with this license plate already exists on your account.");

            if (await HasActiveReservationOrSessionAsync(vehicle.Id, now))
                throw new InvalidOperationException("Cannot change the license plate of a vehicle while it has an active reservation or an ongoing parking session.");
        }

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        if (dto.SetAsDefault == true && !vehicle.IsDefault)
        {
            await ClearCurrentDefaultAsync(customerId, now, excludeVehicleId: vehicle.Id);
            vehicle.IsDefault = true;
        }
        else if (dto.SetAsDefault == false && vehicle.IsDefault)
        {
            var replacement = await dbContext.Vehicles
                .Where(v => v.CustomerId == customerId && v.IsActive && v.Id != vehicle.Id)
                .OrderByDescending(v => v.CreatedAtUtc)
                .FirstOrDefaultAsync();

            if (replacement is not null)
            {
                vehicle.IsDefault = false;
                vehicle.UpdatedAtUtc = now;
                await dbContext.SaveChangesAsync();

                replacement.IsDefault = true;
                replacement.UpdatedAtUtc = now;
            }
        }

        vehicle.PlateNormalized = plateNormalized;
        vehicle.PlateDisplay = plateDisplay;
        vehicle.Make = NormalizeOptionalText(dto.Make);
        vehicle.Model = NormalizeOptionalText(dto.Model);
        vehicle.Color = NormalizeOptionalText(dto.Color);
        vehicle.BodyType = bodyType;
        vehicle.UpdatedAtUtc = now;

        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();

        return MapToDto(vehicle);
    }

    public async Task<VehicleDto> SetDefaultVehicleAsync(Guid userId, Guid vehicleId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var vehicle = await dbContext.Vehicles
            .SingleOrDefaultAsync(v => v.Id == vehicleId && v.CustomerId == customerId && v.IsActive);

        if (vehicle is null)
            throw new KeyNotFoundException("Vehicle not found.");

        if (!vehicle.IsDefault)
        {
            var now = DateTime.UtcNow;
            await using var tx = await dbContext.Database.BeginTransactionAsync();

            await ClearCurrentDefaultAsync(customerId, now, excludeVehicleId: vehicle.Id);

            vehicle.IsDefault = true;
            vehicle.UpdatedAtUtc = now;

            await dbContext.SaveChangesAsync();
            await tx.CommitAsync();
        }

        return MapToDto(vehicle);
    }

    public async Task DeleteVehicleAsync(Guid userId, Guid vehicleId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var vehicle = await dbContext.Vehicles
            .SingleOrDefaultAsync(v => v.Id == vehicleId && v.CustomerId == customerId && v.IsActive);

        if (vehicle is null)
            throw new KeyNotFoundException("Vehicle not found.");

        var now = DateTime.UtcNow;

        if (await HasActiveReservationOrSessionAsync(vehicle.Id, now))
            throw new InvalidOperationException("Cannot delete a vehicle that has an active reservation or an ongoing parking session.");

        var wasDefault = vehicle.IsDefault;

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        vehicle.IsActive = false;
        vehicle.IsDefault = false;
        vehicle.DeactivatedAtUtc = now;
        vehicle.UpdatedAtUtc = now;

        await dbContext.SaveChangesAsync();

        if (wasDefault)
        {
            var nextDefault = await dbContext.Vehicles
                .Where(v => v.CustomerId == customerId && v.IsActive)
                .OrderByDescending(v => v.CreatedAtUtc)
                .FirstOrDefaultAsync();

            if (nextDefault is not null)
            {
                nextDefault.IsDefault = true;
                nextDefault.UpdatedAtUtc = now;
                await dbContext.SaveChangesAsync();
            }
        }

        await tx.CommitAsync();
    }

    private async Task<bool> HasActiveReservationOrSessionAsync(Guid vehicleId, DateTime now)
    {
        var hasOngoingSession = await dbContext.ParkingSessions
            .AnyAsync(ps => ps.VehicleId == vehicleId && ps.ActualExitUtc == null);

        if (hasOngoingSession)
            return true;

        var hasActiveReservation = await dbContext.Reservations
            .AnyAsync(r => r.VehicleId == vehicleId
                && (r.Status == ReservationStatus.Confirmed
                    || r.Status == ReservationStatus.CheckedIn
                    || (r.Status == ReservationStatus.PendingPayment && (r.PaymentDueAtUtc == null || r.PaymentDueAtUtc > now))));

        return hasActiveReservation;
    }

    private async Task ClearCurrentDefaultAsync(Guid customerId, DateTime now, Guid? excludeVehicleId = null)
    {
        var currentDefaults = await dbContext.Vehicles
            .Where(v => v.CustomerId == customerId && v.IsActive && v.IsDefault && (excludeVehicleId == null || v.Id != excludeVehicleId.Value))
            .ToListAsync();

        if (currentDefaults.Count > 0)
        {
            foreach (var existing in currentDefaults)
            {
                existing.IsDefault = false;
                existing.UpdatedAtUtc = now;
            }

            // Persist before setting the new default so UX_Vehicles_DefaultPerCustomer is never violated
            await dbContext.SaveChangesAsync();
        }
    }

    private async Task<Guid> ResolveActiveCustomerIdAsync(Guid userId)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(u => u.CustomerProfile)
            .SingleOrDefaultAsync(u => u.Id == userId);

        if (user is null || user.AccountStatus != AccountStatus.Active)
            throw new UnauthorizedAccessException("Account is not active or could not be found.");

        if (user.CustomerProfile is null)
            throw new InvalidOperationException("Vehicles are only available for customer accounts.");

        if (user.CustomerProfile.IsBanned)
            throw new UnauthorizedAccessException("Your account has been banned.");

        return user.CustomerProfile.Id;
    }

    private static VehicleBodyType ResolveBodyType(VehicleBodyType? requested)
    {
        if (!requested.HasValue)
            return VehicleBodyType.Sedan;

        if (!Enum.IsDefined(requested.Value))
            throw new ArgumentException("Invalid vehicle body type. Allowed values are Sedan (1), Suv (2), Hatchback (3), Coupe (4), Pickup (5), Van (6), and Other (7).");

        return requested.Value;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim();
    }

    private static VehicleDto MapToDto(Vehicle vehicle)
    {
        return new VehicleDto
        {
            Id = vehicle.Id,
            PlateNormalized = vehicle.PlateNormalized,
            PlateDisplay = vehicle.PlateDisplay,
            Make = vehicle.Make,
            Model = vehicle.Model,
            Color = vehicle.Color,
            BodyType = vehicle.BodyType,
            BodyTypeName = vehicle.BodyType switch
            {
                VehicleBodyType.Suv => "SUV",
                _ => vehicle.BodyType.ToString()
            },
            IsDefault = vehicle.IsDefault,
            CreatedAtUtc = vehicle.CreatedAtUtc,
            UpdatedAtUtc = vehicle.UpdatedAtUtc
        };
    }
}
