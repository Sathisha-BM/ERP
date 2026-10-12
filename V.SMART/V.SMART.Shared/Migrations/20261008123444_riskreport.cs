using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class riskreport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Information",
                table: "MfgPo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RiskAnalysisMaster",
                columns: table => new
                {
                    RiskMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewHeaders = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAnalysisMaster", x => x.RiskMasterId);
                });

            migrationBuilder.CreateTable(
                name: "RiskAnalysisReport",
                columns: table => new
                {
                    RiskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RiskDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    RevieJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAnalysisReport", x => x.RiskId);
                    table.ForeignKey(
                        name: "FK_RiskAnalysisReport_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RiskAnalysisReportSub",
                columns: table => new
                {
                    RiskSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskId = table.Column<int>(type: "int", nullable: false),
                    RefEnquirySubId = table.Column<int>(type: "int", nullable: true),
                    RefPoSubId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAnalysisReportSub", x => x.RiskSubId);
                    table.ForeignKey(
                        name: "FK_RiskAnalysisReportSub_EnquirySalesSub_RefEnquirySubId",
                        column: x => x.RefEnquirySubId,
                        principalTable: "EnquirySalesSub",
                        principalColumn: "EnquirySubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalysisReportSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RiskAnalysisReportSub_MfgPoSub_RefPoSubId",
                        column: x => x.RefPoSubId,
                        principalTable: "MfgPoSub",
                        principalColumn: "PoSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalysisReportSub_RiskAnalysisReport_RiskId",
                        column: x => x.RiskId,
                        principalTable: "RiskAnalysisReport",
                        principalColumn: "RiskId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "Navigation", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 175, false, "riskAnalysisMasterList", 175, "RiskAnalysisMaster" },
                    { 176, false, "riskAnalysisReportList", 176, "RiskAnalysisReport" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalysisReport_CustId",
                table: "RiskAnalysisReport",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalysisReportSub_ItemId",
                table: "RiskAnalysisReportSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalysisReportSub_RefEnquirySubId",
                table: "RiskAnalysisReportSub",
                column: "RefEnquirySubId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalysisReportSub_RefPoSubId",
                table: "RiskAnalysisReportSub",
                column: "RefPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalysisReportSub_RiskId",
                table: "RiskAnalysisReportSub",
                column: "RiskId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskAnalysisMaster");

            migrationBuilder.DropTable(
                name: "RiskAnalysisReportSub");

            migrationBuilder.DropTable(
                name: "RiskAnalysisReport");

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DropColumn(
                name: "Information",
                table: "MfgPo");
        }
    }
}
