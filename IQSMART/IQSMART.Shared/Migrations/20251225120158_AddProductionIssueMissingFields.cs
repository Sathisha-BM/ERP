using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionIssueMissingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustId",
                table: "ProductionIssueComp",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMultipleMode",
                table: "ProductionIssueComp",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSingleInMode",
                table: "ProductionIssueComp",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSingleOutMode",
                table: "ProductionIssueComp",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "StoreInterTrans",
                columns: table => new
                {
                    ISTId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ISTNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ISTDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StoreAddId = table.Column<int>(type: "int", nullable: false),
                    StoreIssueId = table.Column<int>(type: "int", nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    MainRemark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreInterTrans", x => x.ISTId);
                    table.ForeignKey(
                        name: "FK_StoreInterTrans_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StoreInterTrans_Stores_StoreAddId",
                        column: x => x.StoreAddId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StoreInterTrans_Stores_StoreIssueId",
                        column: x => x.StoreIssueId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StoreInterTransSub",
                columns: table => new
                {
                    ISTSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ISTId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreInterTransSub", x => x.ISTSubId);
                    table.ForeignKey(
                        name: "FK_StoreInterTransSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StoreInterTransSub_StoreInterTrans_ISTId",
                        column: x => x.ISTId,
                        principalTable: "StoreInterTrans",
                        principalColumn: "ISTId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 69, false, 69, "Inter Store Transfer" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 69, true, true, true, true, null, null, false, null, 69, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueComp_CustId",
                table: "ProductionIssueComp",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreInterTrans_CostId",
                table: "StoreInterTrans",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreInterTrans_StoreAddId",
                table: "StoreInterTrans",
                column: "StoreAddId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreInterTrans_StoreIssueId",
                table: "StoreInterTrans",
                column: "StoreIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreInterTransSub_ISTId",
                table: "StoreInterTransSub",
                column: "ISTId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreInterTransSub_ItemId",
                table: "StoreInterTransSub",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueComp_Customer_CustId",
                table: "ProductionIssueComp",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueComp_Customer_CustId",
                table: "ProductionIssueComp");

            migrationBuilder.DropTable(
                name: "StoreInterTransSub");

            migrationBuilder.DropTable(
                name: "StoreInterTrans");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueComp_CustId",
                table: "ProductionIssueComp");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DropColumn(
                name: "CustId",
                table: "ProductionIssueComp");

            migrationBuilder.DropColumn(
                name: "IsMultipleMode",
                table: "ProductionIssueComp");

            migrationBuilder.DropColumn(
                name: "IsSingleInMode",
                table: "ProductionIssueComp");

            migrationBuilder.DropColumn(
                name: "IsSingleOutMode",
                table: "ProductionIssueComp");
        }
    }
}
