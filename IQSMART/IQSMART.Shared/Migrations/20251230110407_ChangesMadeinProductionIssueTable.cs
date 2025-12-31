using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesMadeinProductionIssueTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MachineId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_MachineId",
                table: "ProductionIssueCompSub",
                column: "MachineId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_Machine_MachineId",
                table: "ProductionIssueCompSub",
                column: "MachineId",
                principalTable: "Machine",
                principalColumn: "MachineId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_Machine_MachineId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_MachineId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "MachineId",
                table: "ProductionIssueCompSub");
        }
    }
}
