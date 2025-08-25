using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class adddedInstantPaycolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BillAvenue",
                table: "payManGateways",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InstantPay",
                table: "payManGateways",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BillAvenue",
                table: "payManGateways");

            migrationBuilder.DropColumn(
                name: "InstantPay",
                table: "payManGateways");
        }
    }
}
