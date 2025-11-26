using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddForenKeyReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobOrderSub_CostCenter_CostCenterId",
                table: "JobOrderSub");

            migrationBuilder.DropIndex(
                name: "IX_JobOrderSub_CostCenterId",
                table: "JobOrderSub");

            migrationBuilder.DropColumn(
                name: "CostCenterId",
                table: "JobOrderSub");

            migrationBuilder.CreateIndex(
                name: "IX_JobOrderSub_CostId",
                table: "JobOrderSub",
                column: "CostId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobOrderSub_CostCenter_CostId",
                table: "JobOrderSub",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobOrderSub_CostCenter_CostId",
                table: "JobOrderSub");

            migrationBuilder.DropIndex(
                name: "IX_JobOrderSub_CostId",
                table: "JobOrderSub");

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId",
                table: "JobOrderSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobOrderSub_CostCenterId",
                table: "JobOrderSub",
                column: "CostCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobOrderSub_CostCenter_CostCenterId",
                table: "JobOrderSub",
                column: "CostCenterId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
