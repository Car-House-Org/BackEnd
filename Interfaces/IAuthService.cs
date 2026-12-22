using System;
using Car_House.DTOs;

namespace Car_House.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterCustomerAsync(RegisterCustomerDto registerCustomerDto, string? deviceInfo, string? ipAddress);

    Task<AuthResponseDto> LoginAsync(LoginDto loginDto, string? deviceInfo, string? ipAddress);

    Task<AuthResponseDto> GoogleAuthAsync(GoogleAuthDto googleAuthDto, string? deviceInfo, string? ipAddress);

    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto refreshTokenDto, string? deviceInfo, string? ipAddress);

    Task LogoutAsync(RefreshTokenDto refreshTokenDto, Guid userId);
}
