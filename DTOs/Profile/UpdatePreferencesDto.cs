using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class UpdatePreferencesDto
{
    [MaxLength(10)]
    public string? PreferredLanguage { get; set; }

    public bool? PrefersDarkMode { get; set; }
}
