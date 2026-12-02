namespace Car_House.Models;

public static class Roles
{
    public const string PlatformAdmin = "PlatformAdmin";
    public const string Customer = "Customer";
    public const string GarageOwner = "GarageOwner";
    public const string GarageEmployee = "GarageEmployee";

    public static readonly string[] All =
    [
        PlatformAdmin,
        Customer,
        GarageOwner,
        GarageEmployee
    ];
}
