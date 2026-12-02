namespace Car_House.Models.Enums;

// Exact employee permission matrix is still To Decide (D-03); flags make it easy to adjust later.
[Flags]
public enum EmployeePermissions
{
    None = 0,
    ViewOperations = 1 << 0,
    ScanQr = 1 << 1,
    ManualEntryExit = 1 << 2,
    RecordOnSitePayment = 1 << 3,
    ManageExceptions = 1 << 4
}
