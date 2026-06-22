using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddIsOnlineFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOnline",
                table: "admin_user",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActivityAt",
                table: "admin_user",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOnline",
                table: "admin_user");

            migrationBuilder.DropColumn(
                name: "LastActivityAt",
                table: "admin_user");
        }
    }
}
