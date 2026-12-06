using System;
using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class LoginDto
{
    [Required]
    public string Identifier { get; set; }

    [Required]
    public string Password { get; set; }
}
