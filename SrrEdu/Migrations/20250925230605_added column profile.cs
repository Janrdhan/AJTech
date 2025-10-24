using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedcolumnprofile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                table: "payInProfiles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardNumber",
                table: "payInProfiles");
        }
    }
}
