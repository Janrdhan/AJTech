using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class payManGatewaysaddedtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PayInCommission",
                table: "payManPayIns",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PaymanCommission",
                table: "payManPayIns",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "payManGateways",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GatewayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayInComm = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PayOutComm = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaymanComm = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payManGateways", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "payManGateways");

            migrationBuilder.DropColumn(
                name: "PayInCommission",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "PaymanCommission",
                table: "payManPayIns");
        }
    }
}
