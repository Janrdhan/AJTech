using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class hdfcmagrtioncloumnsaddded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CarporateCardMarigin",
                table: "payManUsers",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HdfcMargin",
                table: "payManUsers",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MasterMarigin",
                table: "payManUsers",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarporateCardMarigin",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "HdfcMargin",
                table: "payManUsers");

            migrationBuilder.DropColumn(
                name: "MasterMarigin",
                table: "payManUsers");
        }
    }
}
