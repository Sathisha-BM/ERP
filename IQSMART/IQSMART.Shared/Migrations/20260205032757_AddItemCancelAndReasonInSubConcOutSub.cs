using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddItemCancelAndReasonInSubConcOutSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubConDcOut_Vendor_VendorCode",
                table: "SubConDcOut");

            migrationBuilder.AlterColumn<string>(
                name: "TransType",
                table: "SubConDcOutSub",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HeatNo",
                table: "SubConDcOutSub",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ItemCancel",
                table: "SubConDcOutSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ItemCancelReason",
                table: "SubConDcOutSub",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VendorCode",
                table: "SubConDcOut",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "SubConDcOut",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<string>(
                name: "CancelReason",
                table: "SubConDcOut",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SubConDcOut_Vendor_VendorCode",
                table: "SubConDcOut",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubConDcOut_Vendor_VendorCode",
                table: "SubConDcOut");

            migrationBuilder.DropColumn(
                name: "ItemCancel",
                table: "SubConDcOutSub");

            migrationBuilder.DropColumn(
                name: "ItemCancelReason",
                table: "SubConDcOutSub");

            migrationBuilder.AlterColumn<string>(
                name: "TransType",
                table: "SubConDcOutSub",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "HeatNo",
                table: "SubConDcOutSub",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VendorCode",
                table: "SubConDcOut",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "SubConDcOut",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CancelReason",
                table: "SubConDcOut",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SubConDcOut_Vendor_VendorCode",
                table: "SubConDcOut",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
