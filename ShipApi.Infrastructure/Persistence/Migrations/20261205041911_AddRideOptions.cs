using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShipApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRideOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Trips",
                type: "numeric(12,0)",
                precision: 12,
                scale: 0,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,0)",
                oldPrecision: 12);

            migrationBuilder.AddColumn<List<string>>(
                name: "RideIds",
                table: "Trips",
                type: "text[]",
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RideIds",
                table: "Trips");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Trips",
                type: "numeric(12,0)",
                precision: 12,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,0)",
                oldPrecision: 12,
                oldScale: 0,
                oldNullable: true);
        }
    }
}
