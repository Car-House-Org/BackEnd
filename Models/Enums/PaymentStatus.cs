namespace Car_House.Models.Enums;

public enum PaymentStatus : byte
{
    Pending = 1,
    Succeeded = 2,
    Failed = 3,
    Refunded = 4,
    Cancelled = 5
}
