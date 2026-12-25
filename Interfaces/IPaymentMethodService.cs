using Car_House.DTOs;

namespace Car_House.Interfaces;

public interface IPaymentMethodService
{
    Task<IReadOnlyList<SavedPaymentMethodDto>> GetPaymentMethodsAsync(Guid userId);
    Task<SavedPaymentMethodDto> AddPaymentMethodAsync(Guid userId, AddPaymentMethodDto dto);
    Task<SavedPaymentMethodDto> UpdatePaymentMethodAsync(Guid userId, Guid paymentMethodId, UpdatePaymentMethodDto dto);
    Task<SavedPaymentMethodDto> SetDefaultPaymentMethodAsync(Guid userId, Guid paymentMethodId);
    Task DeletePaymentMethodAsync(Guid userId, Guid paymentMethodId);
}
