using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AniYume.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddedMaxCountsAndTimesForLoginAndVerifyCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfAttempts",
                table: "Users");

            migrationBuilder.AddColumn<DateTime>(
                name: "CodeEndUtc",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockoutEndUtc",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfAttemptsCode",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfAttemptsLogin",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeEndUtc",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LockoutEndUtc",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NumberOfAttemptsCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NumberOfAttemptsLogin",
                table: "Users");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfAttempts",
                table: "Users",
                type: "integer",
                nullable: true);
        }
    }
}
