using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Suupef.RRMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRetailerTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Retailers",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedAt",
                table: "Retailers",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Retailers");

            migrationBuilder.DropColumn(
                name: "ModifiedAt",
                table: "Retailers");
        }
    }
}
