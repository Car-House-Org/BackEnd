using System;
using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class RegisterCustomerDto
{
    [Required, MaxLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string Identifier { get; set; } = string.Empty; // Phone number OR email

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the Terms & Parking Regulations.")]
    public bool AcceptedTerms { get; set; }
}
