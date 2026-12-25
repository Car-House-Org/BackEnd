using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Car_House.DTOs;

public class UploadProfilePictureDto
{
    [Required]
    public IFormFile File { get; set; } = null!;
}
