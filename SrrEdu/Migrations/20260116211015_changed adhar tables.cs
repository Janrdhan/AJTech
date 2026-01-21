using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class changedadhartables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubmittedAt",
                table: "panDetails",
                newName: "Dob");

            migrationBuilder.RenameColumn(
                name: "PanMasked",
                table: "panDetails",
                newName: "XmlFileUrl");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "panDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameOnPan",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PanType",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceId",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserPhone",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VerificationId",
                table: "panDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "NameOnPan",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "PanType",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "UserPhone",
                table: "panDetails");

            migrationBuilder.DropColumn(
                name: "VerificationId",
                table: "panDetails");

            migrationBuilder.RenameColumn(
                name: "XmlFileUrl",
                table: "panDetails",
                newName: "PanMasked");

            migrationBuilder.RenameColumn(
                name: "Dob",
                table: "panDetails",
                newName: "SubmittedAt");
        }
    }
}
