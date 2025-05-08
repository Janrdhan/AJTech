using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedcolumnsinuserstable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CCBill",
                table: "payManUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayIn",
                table: "payManUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayOut",
                table: "payManUsers",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CCBill",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "PayIn",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "PayOut",
                table: "payManUsers");
        }
    }
}
