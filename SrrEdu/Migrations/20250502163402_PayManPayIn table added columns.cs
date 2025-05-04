using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class PayManPayIntableaddedcolumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "payManPayIns",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardBrand",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "payManPayIns",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EaseCardNum",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EasePayId",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gateway",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsCorporate",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "payManPayIns",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TxnId",
                table: "payManPayIns",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "CardBrand",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "CardNumber",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "EaseCardNum",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "EasePayId",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "Gateway",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "IsCorporate",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "payManPayIns");

            migrationBuilder.DropColumn(
                name: "TxnId",
                table: "payManPayIns");
        }
    }
}
