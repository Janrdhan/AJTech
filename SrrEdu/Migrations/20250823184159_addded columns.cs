using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class adddedcolumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "billAvenueCreditCardBillers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentModes",
                table: "billAvenueCreditCardBillers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "billAvenueCreditCardBillers");

            migrationBuilder.DropColumn(
                name: "PaymentModes",
                table: "billAvenueCreditCardBillers");
        }
    }
}
