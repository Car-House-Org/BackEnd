using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Car_House.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsBanned = table.Column<bool>(type: "bit", nullable: false),
                    BanReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerID);
                    table.CheckConstraint("CK_Customer_Contact", "[Email] IS NOT NULL OR [Phone] IS NOT NULL");
                    table.CheckConstraint("CK_Customer_Pass", "([Role] = 'Guest' AND [PasswordHash] IS NULL) OR ([Role] = 'User' AND [PasswordHash] IS NOT NULL)");
                    table.CheckConstraint("CK_Customer_Role", "[Role] IN ('User','Guest')");
                });

            migrationBuilder.CreateTable(
                name: "Facilities",
                columns: table => new
                {
                    FacilityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacilityName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facilities", x => x.FacilityId);
                });

            migrationBuilder.CreateTable(
                name: "Garages",
                columns: table => new
                {
                    GarageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GarageName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GaragePhoto = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    AppCapacity = table.Column<int>(type: "int", nullable: false),
                    GraceTime = table.Column<int>(type: "int", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    PartialHourRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    DailyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    DepositAmount = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CloseTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Garages", x => x.GarageID);
                    table.CheckConstraint("CK_Garage_AppCapacity", "[AppCapacity] >= 0");
                    table.CheckConstraint("CK_Garage_DailyRate", "[DailyRate] >= [HourlyRate]");
                    table.CheckConstraint("CK_Garage_Deposit", "[DepositAmount] >= 0");
                    table.CheckConstraint("CK_Garage_HourlyRate", "[HourlyRate] >= 0");
                    table.CheckConstraint("CK_Garage_PartialRate", "[PartialHourRate] >= 0 AND [PartialHourRate] <= [HourlyRate]");
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    VehicleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicensePlate = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    userId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.VehicleId);
                    table.ForeignKey(
                        name: "FK_Vehicles_Customers_userId",
                        column: x => x.userId,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FacilitiesInGarages",
                columns: table => new
                {
                    FacilityId = table.Column<int>(type: "int", nullable: false),
                    GarageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacilitiesInGarages", x => new { x.FacilityId, x.GarageId });
                    table.ForeignKey(
                        name: "FK_FacilitiesInGarages_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "FacilityId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FacilitiesInGarages_Garages_GarageId",
                        column: x => x.GarageId,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GarageFloors",
                columns: table => new
                {
                    FloorNumber = table.Column<int>(type: "int", nullable: false),
                    GarageId = table.Column<int>(type: "int", nullable: false),
                    FloorCapacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarageFloors", x => new { x.FloorNumber, x.GarageId });
                    table.CheckConstraint("CK_Floor_Capacity", "[FloorCapacity] > 0");
                    table.ForeignKey(
                        name: "FK_GarageFloors_Garages_GarageId",
                        column: x => x.GarageId,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GarageStaffs",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    JobDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    isAdmin = table.Column<bool>(type: "bit", nullable: false),
                    GarageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarageStaffs", x => x.StaffId);
                    table.ForeignKey(
                        name: "FK_GarageStaffs_Garages_GarageId",
                        column: x => x.GarageId,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserFavorites",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    GarageID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFavorites", x => new { x.CustomerID, x.GarageID });
                    table.ForeignKey(
                        name: "FK_UserFavorites_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserFavorites_Garages_GarageID",
                        column: x => x.GarageID,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserReviews",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    GarageID = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<byte>(type: "tinyint", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserReviews", x => new { x.CustomerID, x.GarageID });
                    table.CheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_UserReviews_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserReviews_Garages_GarageID",
                        column: x => x.GarageID,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AIAlerts",
                columns: table => new
                {
                    AlertId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    AlertMessage = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LicensePlate = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isResolved = table.Column<bool>(type: "bit", nullable: false),
                    Confidence = table.Column<decimal>(type: "decimal(4,3)", precision: 4, scale: 3, nullable: true),
                    GarageId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIAlerts", x => x.AlertId);
                    table.CheckConstraint("CK_Alert_Confidence", "[Confidence] >= 0 AND [Confidence] <= 1");
                    table.CheckConstraint("CK_Alert_Type", "[AlertType] IN ('Banned vehicle','Unregistered vehicle','Incorrect parking','Low-confidence plate')");
                    table.ForeignKey(
                        name: "FK_AIAlerts_Garages_GarageId",
                        column: x => x.GarageId,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AIAlerts_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSessions",
                columns: table => new
                {
                    SessionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReservedDuration = table.Column<int>(type: "int", nullable: true),
                    RequestedFloor = table.Column<int>(type: "int", nullable: true),
                    ExtensionMinutes = table.Column<int>(type: "int", nullable: true),
                    EnterTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExitTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    TotalFee = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    VehicleID = table.Column<int>(type: "int", nullable: false),
                    GarageID = table.Column<int>(type: "int", nullable: false),
                    FloorNumber = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSessions", x => x.SessionID);
                    table.CheckConstraint("CK_Session_Duration", "[ReservedDuration] > 0");
                    table.CheckConstraint("CK_Session_ExitTime", "[ExitTime] IS NULL OR [EnterTime] IS NULL OR [ExitTime] > [EnterTime]");
                    table.CheckConstraint("CK_Session_Extension", "[ExtensionMinutes] IN (10, 30, 45)");
                    table.CheckConstraint("CK_Session_Fee", "[TotalFee] >= 0");
                    table.CheckConstraint("CK_Session_Status", "[Status] IN ('Booked','Active','Completed','Cancelled','No Show')");
                    table.CheckConstraint("CK_Session_Type", "[Type] IN ('WalkIn','Reserved')");
                    table.ForeignKey(
                        name: "FK_ParkingSessions_Customers_UserID",
                        column: x => x.UserID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParkingSessions_GarageFloors_FloorNumber_GarageID",
                        columns: x => new { x.FloorNumber, x.GarageID },
                        principalTable: "GarageFloors",
                        principalColumns: new[] { "FloorNumber", "GarageId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParkingSessions_GarageFloors_RequestedFloor_GarageID",
                        columns: x => new { x.RequestedFloor, x.GarageID },
                        principalTable: "GarageFloors",
                        principalColumns: new[] { "FloorNumber", "GarageId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParkingSessions_Garages_GarageID",
                        column: x => x.GarageID,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParkingSessions_Vehicles_VehicleID",
                        column: x => x.VehicleID,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    LogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActorType = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    ChangeLog = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GarageID = table.Column<int>(type: "int", nullable: false),
                    StaffID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.LogID);
                    table.CheckConstraint("CK_Audit_Actor", "([ActorType] = 'Staff' AND [StaffID] IS NOT NULL) OR ([ActorType] = 'System' AND [StaffID] IS NULL)");
                    table.ForeignKey(
                        name: "FK_AuditLogs_GarageStaffs_StaffID",
                        column: x => x.StaffID,
                        principalTable: "GarageStaffs",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Garages_GarageID",
                        column: x => x.GarageID,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleBans",
                columns: table => new
                {
                    BanID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BanReason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    LicensePlate = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    VehicleID = table.Column<int>(type: "int", nullable: true),
                    GarageID = table.Column<int>(type: "int", nullable: false),
                    BannedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleBans", x => x.BanID);
                    table.CheckConstraint("CK_Ban_Status", "[Status] IN ('In Review','Active','Lifted')");
                    table.CheckConstraint("CK_Ban_Vehicle", "[VehicleID] IS NOT NULL OR [LicensePlate] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_VehicleBans_GarageStaffs_BannedBy",
                        column: x => x.BannedBy,
                        principalTable: "GarageStaffs",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VehicleBans_Garages_GarageID",
                        column: x => x.GarageID,
                        principalTable: "Garages",
                        principalColumn: "GarageID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VehicleBans_Vehicles_VehicleID",
                        column: x => x.VehicleID,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSessionSnapshots",
                columns: table => new
                {
                    SnapshotID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionID = table.Column<int>(type: "int", nullable: false),
                    ReservedHourlyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    ReservedPartialHourRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    ReservedDailyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    ReservedDepositAmount = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    GraceEndTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSessionSnapshots", x => x.SnapshotID);
                    table.ForeignKey(
                        name: "FK_ParkingSessionSnapshots_ParkingSessions_SessionID",
                        column: x => x.SessionID,
                        principalTable: "ParkingSessions",
                        principalColumn: "SessionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SessionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.CheckConstraint("CK_Payment_Amount", "[Amount] >= 0");
                    table.CheckConstraint("CK_Payment_Purpose", "[Purpose] IN ('Deposit','Final')");
                    table.CheckConstraint("CK_Payment_Status", "[Status] IN ('Pending','Success','Failed','TimedOut','Refunded')");
                    table.CheckConstraint("CK_Payment_Type", "[Type] IN ('Cash','Visa')");
                    table.ForeignKey(
                        name: "FK_Payments_ParkingSessions_SessionID",
                        column: x => x.SessionID,
                        principalTable: "ParkingSessions",
                        principalColumn: "SessionID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AIAlerts_GarageId",
                table: "AIAlerts",
                column: "GarageId");

            migrationBuilder.CreateIndex(
                name: "IX_AIAlerts_VehicleId",
                table: "AIAlerts",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_GarageID",
                table: "AuditLogs",
                column: "GarageID");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_StaffID",
                table: "AuditLogs",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Phone",
                table: "Customers",
                column: "Phone",
                unique: true,
                filter: "[Phone] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Facilities_FacilityName",
                table: "Facilities",
                column: "FacilityName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FacilitiesInGarages_GarageId",
                table: "FacilitiesInGarages",
                column: "GarageId");

            migrationBuilder.CreateIndex(
                name: "IX_GarageFloors_GarageId",
                table: "GarageFloors",
                column: "GarageId");

            migrationBuilder.CreateIndex(
                name: "IX_GarageStaffs_Email",
                table: "GarageStaffs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GarageStaffs_GarageId",
                table: "GarageStaffs",
                column: "GarageId");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_FloorNumber_GarageID",
                table: "ParkingSessions",
                columns: new[] { "FloorNumber", "GarageID" });

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_GarageID",
                table: "ParkingSessions",
                column: "GarageID");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_RequestedFloor_GarageID",
                table: "ParkingSessions",
                columns: new[] { "RequestedFloor", "GarageID" });

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_UserID",
                table: "ParkingSessions",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_VehicleID",
                table: "ParkingSessions",
                column: "VehicleID");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessionSnapshots_SessionID",
                table: "ParkingSessionSnapshots",
                column: "SessionID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SessionID",
                table: "Payments",
                column: "SessionID");

            migrationBuilder.CreateIndex(
                name: "IX_UserFavorites_GarageID",
                table: "UserFavorites",
                column: "GarageID");

            migrationBuilder.CreateIndex(
                name: "IX_UserReviews_GarageID",
                table: "UserReviews",
                column: "GarageID");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleBans_BannedBy",
                table: "VehicleBans",
                column: "BannedBy");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleBans_GarageID",
                table: "VehicleBans",
                column: "GarageID");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleBans_VehicleID",
                table: "VehicleBans",
                column: "VehicleID");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_LicensePlate",
                table: "Vehicles",
                column: "LicensePlate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_userId",
                table: "Vehicles",
                column: "userId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIAlerts");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "FacilitiesInGarages");

            migrationBuilder.DropTable(
                name: "ParkingSessionSnapshots");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "UserFavorites");

            migrationBuilder.DropTable(
                name: "UserReviews");

            migrationBuilder.DropTable(
                name: "VehicleBans");

            migrationBuilder.DropTable(
                name: "Facilities");

            migrationBuilder.DropTable(
                name: "ParkingSessions");

            migrationBuilder.DropTable(
                name: "GarageStaffs");

            migrationBuilder.DropTable(
                name: "GarageFloors");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Garages");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
