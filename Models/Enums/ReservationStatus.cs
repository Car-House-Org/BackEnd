namespace Car_House.Models.Enums;

public enum ReservationStatus : byte
{
    PendingPayment = 1,
    Confirmed = 2,
    CheckedIn = 3,
    Completed = 4,
    Cancelled = 5,
    NoShow = 6,
    Expired = 7
}
