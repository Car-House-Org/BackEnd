namespace Car_House.DTOs;

public class ProfileResponseDto
{
    public Guid UserId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? GarageOwnerId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;

    public string? Email { get; set; }
    public bool IsEmailConfirmed { get; set; }

    public string? PhoneNumber { get; set; }
    public bool IsPhoneConfirmed { get; set; }

    public DateOnly? DateOfBirth { get; set; }
    public string? ProfilePictureUrl { get; set; }

    public bool HasPassword { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    public bool PrefersDarkMode { get; set; } = true;

    public IList<string> Roles { get; set; } = new List<string>();

    //Garage owner info (populated when user has GarageOwnerProfile)
    public string? BusinessName { get; set; }
    public bool? IsOwnerVerified { get; set; }

    // Profile screen counters
    public int VehiclesCount { get; set; }
    public int FavoriteGaragesCount { get; set; }
    public int PaymentMethodsCount { get; set; }
    public int UnreadNotificationsCount { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
