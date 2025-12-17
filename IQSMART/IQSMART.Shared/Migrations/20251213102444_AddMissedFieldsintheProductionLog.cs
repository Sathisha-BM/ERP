using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddMissedFieldsintheProductionLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionLog_Stores_ReturnStoreId",
                table: "ProductionLog");

            migrationBuilder.DropIndex(
                name: "IX_ProductionLog_ReturnStoreId",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "ReturnStoreId",
                table: "ProductionLog");

            migrationBuilder.AddColumn<decimal>(
                name: "BonusAmount",
                table: "ProductionLog",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BonusEfficiencyPercent",
                table: "ProductionLog",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EfficiencyPercent",
                table: "ProductionLog",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ExpectedQty",
                table: "ProductionLog",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsBonusApplicable",
                table: "ProductionLog",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MachineUtilizationPercent",
                table: "ProductionLog",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Possible",
                table: "ProductionLog",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RCQty",
                table: "ProductionLog",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StandardCostPerHour",
                table: "ProductionLog",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StandardQtyPerHour",
                table: "ProductionLog",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TargetQtyForTotalHours",
                table: "ProductionLog",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TargetQtyPerHour",
                table: "ProductionLog",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BonusAmount",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "BonusEfficiencyPercent",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "EfficiencyPercent",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "ExpectedQty",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "IsBonusApplicable",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "MachineUtilizationPercent",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "Possible",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "RCQty",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "StandardCostPerHour",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "StandardQtyPerHour",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "TargetQtyForTotalHours",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "TargetQtyPerHour",
                table: "ProductionLog");

            migrationBuilder.AddColumn<int>(
                name: "ReturnStoreId",
                table: "ProductionLog",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLog_ReturnStoreId",
                table: "ProductionLog",
                column: "ReturnStoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionLog_Stores_ReturnStoreId",
                table: "ProductionLog",
                column: "ReturnStoreId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
