using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSomeMoreFieldsinProductionReturnAssy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefJobOrderId",
                table: "ProductionReturnAssySub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlNo",
                table: "ProductionReturnAssySub",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReturnBy",
                table: "ProductionReturnAssy",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssySub_RefJobOrderId",
                table: "ProductionReturnAssySub",
                column: "RefJobOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssySub_JobOrder_RefJobOrderId",
                table: "ProductionReturnAssySub",
                column: "RefJobOrderId",
                principalTable: "JobOrder",
                principalColumn: "JobId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssySub_JobOrder_RefJobOrderId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnAssySub_RefJobOrderId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropColumn(
                name: "RefJobOrderId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropColumn(
                name: "SlNo",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropColumn(
                name: "ReturnBy",
                table: "ProductionReturnAssy");
        }
    }
}
