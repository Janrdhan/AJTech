using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SrrEdu.Migrations
{
    /// <inheritdoc />
    public partial class changedadhartable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VerifiedAt",
                table: "aadharKycDetails",
                newName: "Dob");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "aadharKycDetails",
                newName: "VerificationId");

            migrationBuilder.RenameColumn(
                name: "Otp",
                table: "aadharKycDetails",
                newName: "XmlFileUrl");

            migrationBuilder.RenameColumn(
                name: "AadharRefId",
                table: "aadharKycDetails",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "AadharNoMasked",
                table: "aadharKycDetails",
                newName: "Pincode");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsVerified",
                table: "aadharKycDetails",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "aadharKycDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AadhaarMasked",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CareOf",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoBase64",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReferenceId",
                table: "aadharKycDetails",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserPhone",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AadhaarMasked",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "CareOf",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "District",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "PhotoBase64",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "aadharKycDetails");

            migrationBuilder.DropColumn(
                name: "UserPhone",
                table: "aadharKycDetails");

            migrationBuilder.RenameColumn(
                name: "XmlFileUrl",
                table: "aadharKycDetails",
                newName: "Otp");

            migrationBuilder.RenameColumn(
                name: "VerificationId",
                table: "aadharKycDetails",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "aadharKycDetails",
                newName: "AadharRefId");

            migrationBuilder.RenameColumn(
                name: "Pincode",
                table: "aadharKycDetails",
                newName: "AadharNoMasked");

            migrationBuilder.RenameColumn(
                name: "Dob",
                table: "aadharKycDetails",
                newName: "VerifiedAt");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "aadharKycDetails",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsVerified",
                table: "aadharKycDetails",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "aadharKycDetails",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
