using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionLogSettingAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionLogSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdStopType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EfficiencyPerc = table.Column<int>(type: "int", nullable: false),
                    Definition = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLogSetting", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ProductionLogSetting",
                columns: new[] { "Id", "Definition", "EfficiencyPerc", "IsActive", "ProdStopType" },
                values: new object[,]
                {
                    { 1, "Time spent on part inspection, testing, quality checks.", 100, true, "Testing" },
                    { 2, "Time lost due to machine failure or mechanical issues.", 100, true, "Machine Breakdown" },
                    { 3, "Delay due to tools not available or not issued.", 100, true, "Tool Shortage" },
                    { 4, "Machine stopped for loading and validating new NC program.", 100, true, "New Program Setup" },
                    { 5, "Waiting for fixture correction, availability, or repair.", 100, true, "Fixture Issue / No Fixture" },
                    { 6, "Operator not available due to workload distribution.", 100, true, "Waiting for Skilled Operator" },
                    { 7, "Operator in meeting or undergoing training.", 100, true, "Meeting / Training" },
                    { 8, "Delay due to material movement or preparation.", 100, true, "Waiting for Load" },
                    { 9, "Routine chip removal to maintain cutting efficiency.", 100, true, "Chip Clearing" },
                    { 10, "Delay for overhead crane or lifting equipment.", 100, true, "Waiting for Crane" },
                    { 11, "Machine stoppage for coolant refilling or circulation checks.", 100, true, "Coolant Refill / Level Low" },
                    { 12, "Shift absence resulting in machine idle time.", 100, true, "Operator Absent" },
                    { 13, "Scheduled maintenance activities.", 100, true, "Planned Maintenance" },
                    { 14, "Grid or internal power shutdown.", 100, true, "Power Failure" },
                    { 15, "Tool presetting or inspection outside machine.", 100, true, "Tool Inspection / Preset" },
                    { 16, "Lack of operator availability resulting in stoppage.", 0, true, "Operator Shortage" },
                    { 17, "Machine stopped due to defects requiring reprocessing.", 0, true, "Rework" },
                    { 18, "Changes done to NC program during production.", 0, true, "Program Editing" },
                    { 19, "Delay in receiving materials or consumables.", 0, true, "Store Delay" },
                    { 20, "Waiting for NC program transfer or file retrieval.", 0, true, "Program Search / Transfer" },
                    { 21, "Grinding delay due to part correction or inaccuracy.", 0, true, "Part Truing / Inaccuracy (Grinding)" },
                    { 22, "Stoppage due to incorrect raw material issued.", 0, true, "Wrong Material Issued" },
                    { 23, "Material found rejected before machining.", 0, true, "Material Quality Issue" },
                    { 24, "Scrap generated requiring stoppage.", 0, true, "In-Process Rejection" },
                    { 25, "Stoppage due to missing or unclear drawing.", 0, true, "Drawing Not Available" },
                    { 26, "Waiting for updated revision drawing or documents.", 0, true, "Revision Change Delay" },
                    { 27, "Stoppage due to missing inspection gauges.", 0, true, "Gauge / Instrument Unavailable" },
                    { 28, "Delays due to slow operation or incorrect methods.", 0, true, "Operator Low Productivity" },
                    { 29, "Operator not working despite machine availability.", 0, true, "Excess Idle Time" },
                    { 30, "Stoppage due to missing production documents.", 0, true, "Document Missing / Route Card Missing" }
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 61, false, 61, "Production Log Setting" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 61, true, true, true, true, null, null, false, null, 61, null, null, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionLogSetting");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 61);
        }
    }
}
