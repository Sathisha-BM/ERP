using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSomUnusedFieldsToProductionLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsQcPassed",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "MachineUtilizationPercent",
                table: "ProductionLog");

            migrationBuilder.RenameColumn(
                name: "QcRemarks",
                table: "ProductionLog",
                newName: "InsNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InsNo",
                table: "ProductionLog",
                newName: "QcRemarks");

            migrationBuilder.AddColumn<bool>(
                name: "IsQcPassed",
                table: "ProductionLog",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MachineUtilizationPercent",
                table: "ProductionLog",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
