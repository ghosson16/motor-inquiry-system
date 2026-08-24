using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Yaqeen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAddressesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "BuildingNumber", "CitizenId", "City", "Street" },
                values: new object[,]
                {
                    { new Guid("0db1ec17-7ef3-44d4-bb26-0fb604289acc"), "1234", new Guid("1884888d-aff5-440c-9b87-02f29b93ff0a"), "Jeddah", "King Fahd Road" },
                    { new Guid("ff845ba1-4d15-4192-b5a3-c5365666e0fd"), "5678", new Guid("8d8de670-1c79-4d95-af74-a37ff86134d0"), "Riyadh", "Olaya Street" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: new Guid("0db1ec17-7ef3-44d4-bb26-0fb604289acc"));

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: new Guid("ff845ba1-4d15-4192-b5a3-c5365666e0fd"));
        }
    }
}
