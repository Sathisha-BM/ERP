using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ProductionSCNCOmpAndSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionSCNComp",
                columns: table => new
                {
                    SCNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SCNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SCNDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AddStoreId = table.Column<int>(type: "int", nullable: true),
                    IssueStoreId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionSCNComp", x => x.SCNId);
                    table.ForeignKey(
                        name: "FK_ProductionSCNComp_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionSCNComp_Stores_IssueStoreId",
                        column: x => x.IssueStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionSCNCompSub",
                columns: table => new
                {
                    SCNSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNId = table.Column<int>(type: "int", nullable: false),
                    RefReturnSubId = table.Column<int>(type: "int", nullable: true),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    AccQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RewQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    InsNO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NCRNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionSCNCompSub", x => x.SCNSubId);
                    table.ForeignKey(
                        name: "FK_ProductionSCNCompSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionSCNCompSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionSCNCompSub_ProductionReturnCompSub_RefReturnSubId",
                        column: x => x.RefReturnSubId,
                        principalTable: "ProductionReturnCompSub",
                        principalColumn: "ReturnSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionSCNCompSub_ProductionSCNComp_SCNId",
                        column: x => x.SCNId,
                        principalTable: "ProductionSCNComp",
                        principalColumn: "SCNId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 71, false, 71, "Production SCN Component" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 71, true, true, true, true, null, null, false, null, 71, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNComp_AddStoreId",
                table: "ProductionSCNComp",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNComp_IssueStoreId",
                table: "ProductionSCNComp",
                column: "IssueStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNCompSub_CostId",
                table: "ProductionSCNCompSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNCompSub_ItemId",
                table: "ProductionSCNCompSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNCompSub_RefReturnSubId",
                table: "ProductionSCNCompSub",
                column: "RefReturnSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNCompSub_SCNId",
                table: "ProductionSCNCompSub",
                column: "SCNId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionSCNCompSub");

            migrationBuilder.DropTable(
                name: "ProductionSCNComp");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 71);
        }
    }
}
