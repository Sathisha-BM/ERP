using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class invitpodc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSameItemPlusForWPo",
                table: "SubConDcOut",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinalShipmentDate",
                table: "MfgPo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "Navigation", "ScreenCode", "ScreenName" },
                values: new object[] { 177, false, "FeasibilityStudyMasterList", 177, "Enquiry Feasibility Master" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DropColumn(
                name: "IsSameItemPlusForWPo",
                table: "SubConDcOut");

            migrationBuilder.DropColumn(
                name: "FinalShipmentDate",
                table: "MfgPo");
        }
    }
}
