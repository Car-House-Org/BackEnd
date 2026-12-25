namespace Car_House.Models.Enums;

public enum TicketStatus : byte
{
    Active = 1,
    CheckedIn = 2,
    Completed = 3,
    Cancelled = 4,
    NoShow = 5,
    Expired = 6,
    Revoked = 7
}
