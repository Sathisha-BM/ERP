using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddFesibilityTabelsToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnquiryFeasibility",
                columns: table => new
                {
                    FesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FesNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FesDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FesDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefEnqId = table.Column<int>(type: "int", nullable: false),
                    RefEnqNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RefEnqDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CompatibilityConfm = table.Column<bool>(type: "bit", nullable: false),
                    QuotRefNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PreparedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnquiryFeasibility", x => x.FesId);
                    table.ForeignKey(
                        name: "FK_EnquiryFeasibility_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EnquiryFeasibilitySub",
                columns: table => new
                {
                    FesSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FesId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    TypeOfProject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BaseMaterial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToolRequired = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpclReqOutsource = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TechCapaBilities = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DelvryTrms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManHrReq = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RiskIfAny = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpclReqCustomer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompbltyConfm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StockAvail = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnquiryFeasibilitySub", x => x.FesSubId);
                    table.ForeignKey(
                        name: "FK_EnquiryFeasibilitySub_EnquiryFeasibility_FesId",
                        column: x => x.FesId,
                        principalTable: "EnquiryFeasibility",
                        principalColumn: "FesId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EnquiryFeasibilitySub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 52, false, 52, "EnquiryFeasibility" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 52, true, true, true, true, null, null, false, null, 52, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryFeasibility_CustId",
                table: "EnquiryFeasibility",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryFeasibilitySub_FesId",
                table: "EnquiryFeasibilitySub",
                column: "FesId");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryFeasibilitySub_ItemId",
                table: "EnquiryFeasibilitySub",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnquiryFeasibilitySub");

            migrationBuilder.DropTable(
                name: "EnquiryFeasibility");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 52);
        }
    }
}
