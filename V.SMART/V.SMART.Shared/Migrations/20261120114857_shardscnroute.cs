using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class shardscnroute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefShardaRcSubId",
                table: "ProductionIssueCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RouteCardTally",
                table: "LabourSCN",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeatId",
                table: "HeatTreatmentSubProcess",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SharadaRouteCard",
                columns: table => new
                {
                    RcId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RCNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    RCDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RCDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    RouteCardCancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShortClose = table.Column<bool>(type: "bit", nullable: false),
                    RouteCardTally = table.Column<bool>(type: "bit", nullable: false),
                    MainRemarks = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    KindofAttention = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CanceledBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsLevel1 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel2 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel3 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel4 = table.Column<bool>(type: "bit", nullable: false),
                    Level1Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Level2Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Level3Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Level4Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Authorized = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsRejected = table.Column<bool>(type: "bit", nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SharadaRouteCard", x => x.RcId);
                    table.ForeignKey(
                        name: "FK_SharadaRouteCard_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TallyPrint",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScrColName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrintName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TallyPrint", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "SharadaRouteCardSub",
                columns: table => new
                {
                    RcSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RCId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UnitConvert = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    AcceptQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RefLabScnSubid = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SharadaRouteCardSub", x => x.RcSubId);
                    table.ForeignKey(
                        name: "FK_SharadaRouteCardSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SharadaRouteCardSub_LabourSCNSub_RefLabScnSubid",
                        column: x => x.RefLabScnSubid,
                        principalTable: "LabourSCNSub",
                        principalColumn: "SCNSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SharadaRouteCardSub_SharadaRouteCard_RCId",
                        column: x => x.RCId,
                        principalTable: "SharadaRouteCard",
                        principalColumn: "RcId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "Navigation", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 189, false, "sharadaroutecard", 189, "SharadaRouteCard" },
                    { 190, false, "tallyupload", 190, "Tally Upload" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueCompSub_RefShardaRcSubId",
                table: "ProductionIssueCompSub",
                column: "RefShardaRcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SharadaRouteCard_CustId",
                table: "SharadaRouteCard",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_SharadaRouteCardSub_ItemId",
                table: "SharadaRouteCardSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SharadaRouteCardSub_RCId",
                table: "SharadaRouteCardSub",
                column: "RCId");

            migrationBuilder.CreateIndex(
                name: "IX_SharadaRouteCardSub_RefLabScnSubid",
                table: "SharadaRouteCardSub",
                column: "RefLabScnSubid");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionIssueCompSub_SharadaRouteCardSub_RefShardaRcSubId",
                table: "ProductionIssueCompSub",
                column: "RefShardaRcSubId",
                principalTable: "SharadaRouteCardSub",
                principalColumn: "RcSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductionIssueCompSub_SharadaRouteCardSub_RefShardaRcSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropTable(
                name: "SharadaRouteCardSub");

            migrationBuilder.DropTable(
                name: "TallyPrint");

            migrationBuilder.DropTable(
                name: "SharadaRouteCard");

            migrationBuilder.DropIndex(
                name: "IX_ProductionIssueCompSub_RefShardaRcSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DropColumn(
                name: "RefShardaRcSubId",
                table: "ProductionIssueCompSub");

            migrationBuilder.DropColumn(
                name: "RouteCardTally",
                table: "LabourSCN");

            migrationBuilder.DropColumn(
                name: "HeatId",
                table: "HeatTreatmentSubProcess");
        }
    }
}
