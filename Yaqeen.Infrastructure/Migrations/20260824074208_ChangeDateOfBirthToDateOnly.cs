using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yaqeen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDateOfBirthToDateOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "DateOfBirth",
                table: "Citizens",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("1884888d-aff5-440c-9b87-02f29b93ff0a"),
                column: "DateOfBirth",
                value: new DateOnly(2005, 8, 5));

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("28ba514b-ce3e-4ef6-8397-4ff0e3491d5f"),
                column: "DateOfBirth",
                value: new DateOnly(2006, 12, 29));

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("8d8de670-1c79-4d95-af74-a37ff86134d0"),
                column: "DateOfBirth",
                value: new DateOnly(2008, 11, 4));

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("e79340d5-87ce-4454-817c-9a190a3c6f91"),
                column: "DateOfBirth",
                value: new DateOnly(2005, 5, 24));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Citizens",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("1884888d-aff5-440c-9b87-02f29b93ff0a"),
                column: "DateOfBirth",
                value: new DateTime(2005, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("28ba514b-ce3e-4ef6-8397-4ff0e3491d5f"),
                column: "DateOfBirth",
                value: new DateTime(2006, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("8d8de670-1c79-4d95-af74-a37ff86134d0"),
                column: "DateOfBirth",
                value: new DateTime(2008, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Citizens",
                keyColumn: "Id",
                keyValue: new Guid("e79340d5-87ce-4454-817c-9a190a3c6f91"),
                column: "DateOfBirth",
                value: new DateTime(2005, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
