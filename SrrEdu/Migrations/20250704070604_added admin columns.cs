using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedadmincolumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CcBill",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayIn",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayOut",
                table: "payManGateways",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CcBill",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PayIn",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PayOut",
                table: "payManGateways");
        }
    }
}
