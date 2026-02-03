using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedgatewaycolumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Easebuzz1",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Easebuzz2",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RazorPay",
                table: "payManGateways",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Easebuzz1",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "Easebuzz2",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "RazorPay",
                table: "payManGateways");
        }
    }
}
