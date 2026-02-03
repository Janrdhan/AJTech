using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addededucolumninuserstable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EduCashfree",
                table: "payManUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Edu",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EduEnableAmount",
                table: "payManGateways",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EduCashfree",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "Edu",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "EduEnableAmount",
                table: "payManGateways");
        }
    }
}
