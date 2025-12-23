using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRoutecardSettingsToScreenManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 3,
                column: "ScreenName",
                value: "Sales-Order");

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { 4, "When enabled, the user must manually define the process sequence, machine, and supplier for the Route Card instead of using predefined item routing.", "Manual RC", false, "Route Card", "Manual Process Allocation" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 3,
                column: "ScreenName",
                value: "SalesOrder");
        }
    }
}
