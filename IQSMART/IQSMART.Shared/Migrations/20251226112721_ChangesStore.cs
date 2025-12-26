using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesStore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BaseSlNo",
                table: "ProductionIssueCompSub",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeatNo",
                table: "ProductionIssueCompSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFirstInGroup",
                table: "ProductionIssueCompSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RCSubId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TempId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TranType",
                table: "ProductionIssueCompSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 3,
                column: "CanIssue",
                value: true);

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 4,
                column: "CanIssue",
                value: true);

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 5,
                column: "CanIssue",
                value: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_RCSubId",
                table: "ProductionIssueCompSub",
                column: "RCSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_RouteCardSub_RCSubId",
                table: "ProductionIssueCompSub",
                column: "RCSubId",
                principalTable: "RouteCardSub",
                principalColumn: "RCSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_RouteCardSub_RCSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_RCSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "BaseSlNo",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "HeatNo",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "IsFirstInGroup",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "RCSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "TempId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "TranType",
                table: "ProductionIssueCompSub");

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 3,
                column: "CanIssue",
                value: false);

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 4,
                column: "CanIssue",
                value: false);

            migrationBuilder.UpdateData(
                table: "Stores",
                keyColumn: "StoreId",
                keyValue: 5,
                column: "CanIssue",
                value: false);
        }
    }
}
