using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class heattreat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Prefix",
                table: "RouteCardRelease",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Prefix",
                table: "RouteCard",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Prefix",
                table: "RiskAnalysisReport",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Prefix",
                table: "EnquiryFeasibility",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HeatTreatmentSubProcess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    POId = table.Column<int>(type: "int", nullable: false),
                    MaterialGrade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WONO = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Temperature = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoakTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoolingMedium = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequiredHardness = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    specialRequirment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChemicalTest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MechanicalTest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UtTest = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeatTreatmentSubProcess", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HeatTreatmentSubProcess");

            migrationBuilder.DropColumn(
                name: "Prefix",
                table: "RouteCardRelease");

            migrationBuilder.DropColumn(
                name: "Prefix",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "Prefix",
                table: "RiskAnalysisReport");

            migrationBuilder.DropColumn(
                name: "Prefix",
                table: "EnquiryFeasibility");
        }
    }
}
