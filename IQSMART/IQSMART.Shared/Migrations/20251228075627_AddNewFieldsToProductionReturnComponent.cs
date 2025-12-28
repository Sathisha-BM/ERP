using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldsToProductionReturnComponent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RcBalQty",
                table: "RouteCard",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "RefPoSubId",
                table: "ProductionReturnCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransType",
                table: "ProductionReturnCompSub",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CustId",
                table: "ProductionReturnComp",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_RefPoSubId",
                table: "ProductionReturnCompSub",
                column: "RefPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnComp_CustId",
                table: "ProductionReturnComp",
                column: "CustId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnComp_Customer_CustId",
                table: "ProductionReturnComp",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_MfgPoSub_RefPoSubId",
                table: "ProductionReturnCompSub",
                column: "RefPoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnComp_Customer_CustId",
                table: "ProductionReturnComp");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_MfgPoSub_RefPoSubId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompSub_RefPoSubId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnComp_CustId",
                table: "ProductionReturnComp");

            migrationBuilder.DropColumn(
                name: "RcBalQty",
                table: "RouteCard");

            migrationBuilder.DropColumn(
                name: "RefPoSubId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "TransType",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "CustId",
                table: "ProductionReturnComp");
        }
    }
}
