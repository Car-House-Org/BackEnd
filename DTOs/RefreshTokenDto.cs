using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
