using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProcessIdAndMachineIdToReturnGrn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MachineId",
                table: "ProductionReturnCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "ProductionReturnCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_MachineId",
                table: "ProductionReturnCompSub",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_ProcessId",
                table: "ProductionReturnCompSub",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_Machine_MachineId",
                table: "ProductionReturnCompSub",
                column: "MachineId",
                principalTable: "Machine",
                principalColumn: "MachineId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_Process_ProcessId",
                table: "ProductionReturnCompSub",
                column: "ProcessId",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_Machine_MachineId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_Process_ProcessId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompSub_MachineId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompSub_ProcessId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "MachineId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "ProductionReturnCompSub");
        }
    }
}
