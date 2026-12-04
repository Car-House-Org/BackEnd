using System;

namespace Car_House.DTOs;

public class AuthResponseDto
{
    public Guid UserId { get; set; }
    public Guid? CustomerId { get; set; }

    public string FullName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public IList<string> Roles { get; set; } = new List<string>();

    public string AccessToken { get; set; }
    public DateTime AccessTokenExpiresAtUtc { get; set; }

    public string RefreshToken { get; set; } = string.Empty;

}
