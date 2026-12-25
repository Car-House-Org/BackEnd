namespace Car_House.Models.Enums;

public enum ParkingSessionStatus : byte
{
    Active = 1,
    AwaitingExitPayment = 2,
    ExitAuthorized = 3,
    Completed = 4,
    ExitedUnpaid = 5,
    ExceptionReview = 6
}
