using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedcsbpayoutcolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CsbbankPayout",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PineLabPayout",
                table: "payManGateways",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CsbbankPayout",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PineLabPayout",
                table: "payManGateways");
        }
    }
}
