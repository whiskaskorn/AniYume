using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AniYume.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumberOfAttempts",
                table: "Users",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfAttempts",
                table: "Users");
        }
    }
}
