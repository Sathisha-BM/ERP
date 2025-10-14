using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseEnquiryAndSubTableToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "SCNGenSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "MaterialIssNoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.CreateTable(
                name: "EnquiryPurchase",
                columns: table => new
                {
                    EnquiryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchORSubCon = table.Column<bool>(type: "bit", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    Prefix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EnquiryNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    EnquiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EnquiryDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EnquiryTally = table.Column<bool>(type: "bit", nullable: false),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    MainRemarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    KindOfAttention = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Cancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsVendorAssign = table.Column<bool>(type: "bit", nullable: false),
                    POCName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    POCContactNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ExpactedReplayDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnquiryPurchase", x => x.EnquiryId);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchase_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnquiryPurchaseSub",
                columns: table => new
                {
                    EnquirySubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    EnquiryId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    RefMReqNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefMReqDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefMReqSubId = table.Column<int>(type: "int", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnquiryPurchaseSub", x => x.EnquirySubId);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchaseSub_CostCenter_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchaseSub_EnquiryPurchase_EnquiryId",
                        column: x => x.EnquiryId,
                        principalTable: "EnquiryPurchase",
                        principalColumn: "EnquiryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchaseSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 49, 49, "EnquiryPurchase" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 49, true, true, true, true, null, null, false, null, 49, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchase_VendorCode",
                table: "EnquiryPurchase",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchaseSub_CostCenterId",
                table: "EnquiryPurchaseSub",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchaseSub_EnquiryId",
                table: "EnquiryPurchaseSub",
                column: "EnquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchaseSub_ItemId",
                table: "EnquiryPurchaseSub",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnquiryPurchaseSub");

            migrationBuilder.DropTable(
                name: "EnquiryPurchase");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "SCNGenSub",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "MaterialIssNoteSub",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);
        }
    }
}
