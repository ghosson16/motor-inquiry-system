using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Yaqeen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Citizens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NationalId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citizens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SequenceNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PlateNumbers = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    PlateLetters = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModelYear = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ChassisNumber = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: false),
                    OwnerNationalId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Citizens",
                columns: new[] { "Id", "DateOfBirth", "FullName", "Gender", "NationalId", "Nationality" },
                values: new object[,]
                {
                    { new Guid("1884888d-aff5-440c-9b87-02f29b93ff0a"), new DateTime(2005, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "saud", 1, "1234567894", "saudi" },
                    { new Guid("28ba514b-ce3e-4ef6-8397-4ff0e3491d5f"), new DateTime(2006, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "hessa", 2, "1234567895", "saudi" },
                    { new Guid("8d8de670-1c79-4d95-af74-a37ff86134d0"), new DateTime(2008, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "raghad", 2, "1234567892", "saudi" },
                    { new Guid("e79340d5-87ce-4454-817c-9a190a3c6f91"), new DateTime(2005, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "faisal", 1, "1234567899", "saudi" }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "ChassisNumber", "Color", "Make", "Model", "ModelYear", "OwnerNationalId", "PlateLetters", "PlateNumbers", "SequenceNumber" },
                values: new object[,]
                {
                    { new Guid("3cdff30d-5239-4653-815c-eb52befcee1d"), "1FA6P8CF5H5123456", "Red", "Ford", "Mustang", 2021, "1234567895", "ABC", "7", "5647382910" },
                    { new Guid("6e173cbe-6184-43b5-bd09-ab1b78babfd1"), "WBA8E1C5XNF123456", "Black", "BMW", "3 Series", 2022, "1234567899", "HJK", "93", "1122334455" },
                    { new Guid("9edb636d-a804-4ee8-bfec-c960f7d445e8"), "5YJ3E1EA5LF123456", "White", "Tesla", "Model 3", 2024, "1234567894", "KMR", "8591", "9876543210" },
                    { new Guid("c577b19a-09a4-4f05-9e78-651104597ca4"), "1NXBR32E4FZ123456", "Silver", "Toyota", "Camry", 2023, "1234567892", "WXY", "482", "1029384756" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citizens_NationalId",
                table: "Citizens",
                column: "NationalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ChassisNumber",
                table: "Vehicles",
                column: "ChassisNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OwnerNationalId",
                table: "Vehicles",
                column: "OwnerNationalId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_SequenceNumber",
                table: "Vehicles",
                column: "SequenceNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Citizens");

            migrationBuilder.DropTable(
                name: "Vehicles");
        }
    }
}
