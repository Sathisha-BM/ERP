using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionIssueCompAndSubToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionIssueComp",
                columns: table => new
                {
                    IssueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssueDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssueToWhom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StoreIssId = table.Column<int>(type: "int", nullable: false),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IssueTally = table.Column<bool>(type: "bit", nullable: false),
                    IssueQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionIssueComp", x => x.IssueId);
                    table.ForeignKey(
                        name: "FK_ProductionIssueComp_Stores_StoreIssId",
                        column: x => x.StoreIssId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductionIssueCompSub",
                columns: table => new
                {
                    IssueSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemInId = table.Column<int>(type: "int", nullable: false),
                    QtyIn = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ItemOutId = table.Column<int>(type: "int", nullable: false),
                    QtyOut = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ItemInBatchNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    ProductionIssueCompIssueId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionIssueCompSub", x => x.IssueSubId);
                    table.ForeignKey(
                        name: "FK_ProductionIssueCompSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueCompSub_Item_ItemInId",
                        column: x => x.ItemInId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueCompSub_Item_ItemOutId",
                        column: x => x.ItemOutId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueCompSub_ProductionIssueAssy_IssueId",
                        column: x => x.IssueId,
                        principalTable: "ProductionIssueAssy",
                        principalColumn: "IssueId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionIssueCompSub_ProductionIssueComp_ProductionIssueCompIssueId",
                        column: x => x.ProductionIssueCompIssueId,
                        principalTable: "ProductionIssueComp",
                        principalColumn: "IssueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 68, false, 68, "Production Issue WO Component" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 68, true, true, true, true, null, null, false, null, 68, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueComp_StoreIssId",
                table: "ProductionIssueComp",
                column: "StoreIssId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_CostId",
                table: "ProductionIssueCompSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_IssueId",
                table: "ProductionIssueCompSub",
                column: "IssueId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_ItemInId",
                table: "ProductionIssueCompSub",
                column: "ItemInId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_ItemOutId",
                table: "ProductionIssueCompSub",
                column: "ItemOutId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_ProductionIssueCompIssueId",
                table: "ProductionIssueCompSub",
                column: "ProductionIssueCompIssueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionIssueCompSub");

            migrationBuilder.DropTable(
                name: "ProductionIssueComp");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 68);
        }
    }
}
