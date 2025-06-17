using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedappidcoulmninusertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "App",
                table: "payManUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Web",
                table: "payManUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WedPWD",
                table: "payManUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "App",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "Web",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "WedPWD",
                table: "payManUsers");
        }
    }
}
