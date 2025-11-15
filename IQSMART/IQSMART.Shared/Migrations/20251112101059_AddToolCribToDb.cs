using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddToolCribToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ToolCribIssue",
                columns: table => new
                {
                    TCId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TCNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TCDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TCDateT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TCTally = table.Column<bool>(type: "bit", nullable: false),
                    IssuedToWhom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryCode = table.Column<int>(type: "int", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: true),
                    ReturnCheck = table.Column<bool>(type: "bit", nullable: false),
                    TCRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolCribIssue", x => x.TCId);
                    table.ForeignKey(
                        name: "FK_ToolCribIssue_Category_CategoryCode",
                        column: x => x.CategoryCode,
                        principalTable: "Category",
                        principalColumn: "CategoryCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToolCribIssue_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToolCribReturns",
                columns: table => new
                {
                    DcId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DcNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DcDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DcDateT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromWhom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoOfItems = table.Column<int>(type: "int", nullable: true),
                    DcRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BreakageRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: true),
                    tmpStoreAddID = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolCribReturns", x => x.DcId);
                    table.ForeignKey(
                        name: "FK_ToolCribReturns_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToolCribIssueSub",
                columns: table => new
                {
                    TCSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TCId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    QtyOut = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TCRowRemarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolCribIssueSub", x => x.TCSubId);
                    table.ForeignKey(
                        name: "FK_ToolCribIssueSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToolCribIssueSub_ToolCribIssue_TCId",
                        column: x => x.TCId,
                        principalTable: "ToolCribIssue",
                        principalColumn: "TCId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToolCribReturnSubs",
                columns: table => new
                {
                    DcSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DcId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    RefTciSubId = table.Column<int>(type: "int", nullable: true),
                    RefTciNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefTciDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UpdateTrack = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RejQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejectionRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RewQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ReworkRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccpQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolCribReturnSubs", x => x.DcSubId);
                    table.ForeignKey(
                        name: "FK_ToolCribReturnSubs_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToolCribReturnSubs_ToolCribIssueSub_RefTciSubId",
                        column: x => x.RefTciSubId,
                        principalTable: "ToolCribIssueSub",
                        principalColumn: "TCSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToolCribReturnSubs_ToolCribReturns_DcId",
                        column: x => x.DcId,
                        principalTable: "ToolCribReturns",
                        principalColumn: "DcId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 57, false, 57, "ToolCribIssue" },
                    { 58, false, 58, "ToolCribReturn" }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 57, true, true, true, true, null, null, false, null, 57, null, null, 1 },
                    { 58, true, true, true, true, null, null, false, null, 58, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribIssue_CategoryCode",
                table: "ToolCribIssue",
                column: "CategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribIssue_StoreId",
                table: "ToolCribIssue",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribIssueSub_ItemId",
                table: "ToolCribIssueSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribIssueSub_TCId",
                table: "ToolCribIssueSub",
                column: "TCId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribReturns_StoreId",
                table: "ToolCribReturns",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribReturnSubs_DcId",
                table: "ToolCribReturnSubs",
                column: "DcId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribReturnSubs_ItemId",
                table: "ToolCribReturnSubs",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolCribReturnSubs_RefTciSubId",
                table: "ToolCribReturnSubs",
                column: "RefTciSubId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToolCribReturnSubs");

            migrationBuilder.DropTable(
                name: "ToolCribIssueSub");

            migrationBuilder.DropTable(
                name: "ToolCribReturns");

            migrationBuilder.DropTable(
                name: "ToolCribIssue");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 58);
        }
    }
}
