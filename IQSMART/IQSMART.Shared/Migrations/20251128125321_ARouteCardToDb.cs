using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ARouteCardToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RouteCard",
                columns: table => new
                {
                    RCId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MfgOrLab = table.Column<bool>(type: "bit", nullable: false),
                    IsManual = table.Column<bool>(type: "bit", nullable: false),
                    RCNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RCDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RCDateNow = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RcQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: true),
                    RefPoId = table.Column<int>(type: "int", nullable: true),
                    RefPoQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    IsAssyOrComp = table.Column<bool>(type: "bit", nullable: false),
                    CompId = table.Column<int>(type: "int", nullable: true),
                    AssyId = table.Column<int>(type: "int", nullable: true),
                    SubAssyId = table.Column<int>(type: "int", nullable: true),
                    SubAssyId2 = table.Column<int>(type: "int", nullable: true),
                    SubAssyId3 = table.Column<int>(type: "int", nullable: true),
                    RMId = table.Column<int>(type: "int", nullable: true),
                    RMReqQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RMWeight = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RMBatchNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsManualProcessRC = table.Column<bool>(type: "bit", nullable: false),
                    IsAutoProcessRC = table.Column<bool>(type: "bit", nullable: false),
                    IsSubProcessRC = table.Column<bool>(type: "bit", nullable: false),
                    IssueStoreId = table.Column<int>(type: "int", nullable: true),
                    AddStoreId = table.Column<int>(type: "int", nullable: true),
                    IsFinalized = table.Column<bool>(type: "bit", nullable: false),
                    IsCancelled = table.Column<bool>(type: "bit", nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BarCodeImage = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    QrCodeImage = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteCard", x => x.RCId);
                    table.ForeignKey(
                        name: "FK_RouteCard_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Item_AssyId",
                        column: x => x.AssyId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Item_CompId",
                        column: x => x.CompId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Item_RMId",
                        column: x => x.RMId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Item_SubAssyId",
                        column: x => x.SubAssyId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Item_SubAssyId2",
                        column: x => x.SubAssyId2,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Item_SubAssyId3",
                        column: x => x.SubAssyId3,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_MfgPo_RefPoId",
                        column: x => x.RefPoId,
                        principalTable: "MfgPo",
                        principalColumn: "PoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCard_Stores_IssueStoreId",
                        column: x => x.IssueStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RouteCardSub",
                columns: table => new
                {
                    RCSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RCId = table.Column<int>(type: "int", nullable: true),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    ProdQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    AccQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RewQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BalanceQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    WithoutProcessQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    NextProcessQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: true),
                    PrevProcessId = table.Column<int>(type: "int", nullable: true),
                    NextProcessId = table.Column<int>(type: "int", nullable: true),
                    SourceType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteCardSub", x => x.RCSubId);
                    table.ForeignKey(
                        name: "FK_RouteCardSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCardSub_Process_NextProcessId",
                        column: x => x.NextProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCardSub_Process_PrevProcessId",
                        column: x => x.PrevProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCardSub_Process_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RouteCardSub_RouteCard_RCId",
                        column: x => x.RCId,
                        principalTable: "RouteCard",
                        principalColumn: "RCId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 60, false, 60, "Route Card" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 60, true, true, true, true, null, null, false, null, 60, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_AddStoreId",
                table: "RouteCard",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_AssyId",
                table: "RouteCard",
                column: "AssyId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_CompId",
                table: "RouteCard",
                column: "CompId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_CustId",
                table: "RouteCard",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_IssueStoreId",
                table: "RouteCard",
                column: "IssueStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_RefPoId",
                table: "RouteCard",
                column: "RefPoId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_RMId",
                table: "RouteCard",
                column: "RMId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_SubAssyId",
                table: "RouteCard",
                column: "SubAssyId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_SubAssyId2",
                table: "RouteCard",
                column: "SubAssyId2");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCard_SubAssyId3",
                table: "RouteCard",
                column: "SubAssyId3");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ItemId",
                table: "RouteCardSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_NextProcessId",
                table: "RouteCardSub",
                column: "NextProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_PrevProcessId",
                table: "RouteCardSub",
                column: "PrevProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_ProcessId",
                table: "RouteCardSub",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteCardSub_RCId",
                table: "RouteCardSub",
                column: "RCId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RouteCardSub");

            migrationBuilder.DropTable(
                name: "RouteCard");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 60);
        }
    }
}
