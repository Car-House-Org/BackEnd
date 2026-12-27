using Car_House.DTOs;

namespace Car_House.Interfaces;

public interface IVehicleService
{
    Task<IReadOnlyList<VehicleDto>> GetVehiclesAsync(Guid userId);
    Task<VehicleDto> GetVehicleByIdAsync(Guid userId, Guid vehicleId);
    Task<VehicleDto> AddVehicleAsync(Guid userId, AddVehicleDto dto);
    Task<VehicleDto> UpdateVehicleAsync(Guid userId, Guid vehicleId, UpdateVehicleDto dto);
    Task<VehicleDto> SetDefaultVehicleAsync(Guid userId, Guid vehicleId);
    Task DeleteVehicleAsync(Guid userId, Guid vehicleId);
}
