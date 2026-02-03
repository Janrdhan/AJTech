using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class addedBillAvenueCreditCardBillerstable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "billAvenueCreditCardBillers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    blr_id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    blr_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    blr_alias_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    blr_category_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    blr_coverage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    blr_response = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_billAvenueCreditCardBillers", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "billAvenueCreditCardBillers");
        }
    }
}
