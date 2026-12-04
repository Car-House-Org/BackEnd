using System;
using Car_House.DTOs;

namespace Car_House.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterCustomerAsync(RegisterCustomerDto registerCustomerDto, string? deviceInfo, string? ipAddress);
}
