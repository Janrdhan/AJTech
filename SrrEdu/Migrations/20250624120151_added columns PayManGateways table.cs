using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedcolumnsPayManGatewaystable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EasebuzzGatewayEnableAmount",
                table: "payManGateways",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PayOutMaxAmount",
                table: "payManGateways",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PayOutMinAmount",
                table: "payManGateways",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PayoutCount",
                table: "payManGateways",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EasebuzzGatewayEnableAmount",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PayOutMaxAmount",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PayOutMinAmount",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PayoutCount",
                table: "payManGateways");
        }
    }
}
