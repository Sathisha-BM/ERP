using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class rrforgqte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MATLSPCN",
                table: "MfgQuoteSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { 42, "When this setting is enabled, Forging Estimation Sheet based upload to Quatation and Add New Field 'MATL.SPCN'.", "QUATATION Excel Upload - ForgingCal", false, "Quotation", "Enable Setting Based on Forging Calculation based upload" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DropColumn(
                name: "MATLSPCN",
                table: "MfgQuoteSub");
        }
    }
}
