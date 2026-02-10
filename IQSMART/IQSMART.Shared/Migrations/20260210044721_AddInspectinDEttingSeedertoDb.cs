using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddInspectinDEttingSeedertoDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "settingname",
                table: "InspectionSettings",
                newName: "SettingName");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "InspectionSettings",
                newName: "Id");

            migrationBuilder.InsertData(
                table: "InspectionSettings",
                columns: new[] { "Id", "SamplesPerSheet", "SettingName" },
                values: new object[] { 1, 15, "Samples Per Sheet" });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 91, false, 91, "Assembly Requirement Analysis" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 91, true, true, true, true, null, null, false, null, 91, null, null, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InspectionSettings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.RenameColumn(
                name: "SettingName",
                table: "InspectionSettings",
                newName: "settingname");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "InspectionSettings",
                newName: "id");
        }
    }
}
