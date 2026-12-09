using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POSInvoiceSystem.Migrations
{
    /// <inheritdoc />
    public partial class IsReceived : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReceived",
                table: "Purchases",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivedDate",
                table: "Purchases",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReceived",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "ReceivedDate",
                table: "Purchases");
        }
    }
}
