using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseTabelsToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PurchaseGRN",
                columns: table => new
                {
                    GRNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GRNNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    GRNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GRNDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    RefDcNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefDcDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefInvNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefInvDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MainRemarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AddStoreId = table.Column<int>(type: "int", nullable: false),
                    NoOfItems = table.Column<int>(type: "int", nullable: true),
                    GRNCancel = table.Column<bool>(type: "bit", nullable: false),
                    GRNTally = table.Column<bool>(type: "bit", nullable: false),
                    IsWithoutPoGRN = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsWithoutInspection = table.Column<bool>(type: "bit", nullable: false),
                    KindofAttention = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseGRN", x => x.GRNId);
                    table.ForeignKey(
                        name: "FK_PurchaseGRN_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseGRN_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseInvoice",
                columns: table => new
                {
                    InvId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    InvDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InvDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    KindOfAttention = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsSameAsShipping = table.Column<bool>(type: "bit", nullable: false),
                    ShipAddrsId = table.Column<int>(type: "int", nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CurrId = table.Column<int>(type: "int", nullable: false),
                    InvTally = table.Column<bool>(type: "bit", nullable: false),
                    IsAcptRejRewQtyRequired = table.Column<bool>(type: "bit", nullable: false),
                    TodayVal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvCancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EWayNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EWayDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsItemWiseDiscAmtOrPerReq = table.Column<bool>(type: "bit", nullable: false),
                    DiscAmtOrPer = table.Column<bool>(type: "bit", nullable: true),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalBasicAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    FreightCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    PackingAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
                    PackingPercent = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    PackingCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    InsuranceAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
                    InsurancePercent = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    InsuranceCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    CGstRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    SGstRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    IGstRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TotalCGSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalSGSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalIGSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    OtherCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TCSAmtOrPer = table.Column<bool>(type: "bit", maxLength: 10, nullable: false),
                    TCSPercent = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TCSAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalTaxable = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsRoundOffEnabled = table.Column<bool>(type: "bit", nullable: false),
                    RoundOff = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TDSAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TermsId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseInvoice", x => x.InvId);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoice_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoice_VendorInDirect_ShipAddrsId",
                        column: x => x.ShipAddrsId,
                        principalTable: "VendorInDirect",
                        principalColumn: "AltVendorCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoice_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseSCN",
                columns: table => new
                {
                    SCNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SCNNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    SCNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SCNDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    AddStoreId = table.Column<int>(type: "int", nullable: false),
                    StoreIssId = table.Column<int>(type: "int", nullable: false),
                    SCNCancel = table.Column<bool>(type: "bit", nullable: false),
                    SCNTally = table.Column<bool>(type: "bit", nullable: false),
                    MainRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KindofAttention = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsLevel1 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel2 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel3 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel4 = table.Column<bool>(type: "bit", nullable: false),
                    Level1Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level2Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level3Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level4Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Authorized = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsRejected = table.Column<bool>(type: "bit", nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseSCN", x => x.SCNId);
                    table.ForeignKey(
                        name: "FK_PurchaseSCN_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseSCN_Stores_StoreIssId",
                        column: x => x.StoreIssId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseSCN_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseGRNSub",
                columns: table => new
                {
                    GRNSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GRNId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    DNQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RMQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    RefPoSubId = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeatNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CancelItemReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseGRNSub", x => x.GRNSubId);
                    table.ForeignKey(
                        name: "FK_PurchaseGRNSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseGRNSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseGRNSub_PurchPoSub_RefPoSubId",
                        column: x => x.RefPoSubId,
                        principalTable: "PurchPoSub",
                        principalColumn: "PoSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseGRNSub_PurchaseGRN_GRNId",
                        column: x => x.GRNId,
                        principalTable: "PurchaseGRN",
                        principalColumn: "GRNId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseSCNSub",
                columns: table => new
                {
                    SCNSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ExtraQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AcceptQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RejectQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ReworkQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    RefGRNSubId = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InspectionNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NCRNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CancelItemReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    QtyConvert = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    HeatNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseSCNSub", x => x.SCNSubId);
                    table.ForeignKey(
                        name: "FK_PurchaseSCNSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseSCNSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseSCNSub_PurchaseGRNSub_RefGRNSubId",
                        column: x => x.RefGRNSubId,
                        principalTable: "PurchaseGRNSub",
                        principalColumn: "GRNSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseSCNSub_PurchaseSCN_SCNId",
                        column: x => x.SCNId,
                        principalTable: "PurchaseSCN",
                        principalColumn: "SCNId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseInvoiceSub",
                columns: table => new
                {
                    InvSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    RefSCNSubId = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejectQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ReworkQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    LineDiscountPercent = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineDiscountAmount = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineBasicAmount = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    LineCGSTRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineSGSTRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineIGSTRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelItemReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseInvoiceSub", x => x.InvSubId);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoiceSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoiceSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoiceSub_PurchaseInvoice_InvId",
                        column: x => x.InvId,
                        principalTable: "PurchaseInvoice",
                        principalColumn: "InvId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoiceSub_PurchaseSCNSub_RefSCNSubId",
                        column: x => x.RefSCNSubId,
                        principalTable: "PurchaseSCNSub",
                        principalColumn: "SCNSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 77, false, 77, "Purchase GRN" },
                    { 78, false, 78, "Purchase SCN" },
                    { 79, false, 79, "Purchase Invoice" }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 77, true, true, true, true, null, null, false, null, 77, null, null, 1 },
                    { 78, true, true, true, true, null, null, false, null, 78, null, null, 1 },
                    { 79, true, true, true, true, null, null, false, null, 79, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRN_AddStoreId",
                table: "PurchaseGRN",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRN_VendorCode",
                table: "PurchaseGRN",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRNSub_CostId",
                table: "PurchaseGRNSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRNSub_GRNId",
                table: "PurchaseGRNSub",
                column: "GRNId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRNSub_ItemId",
                table: "PurchaseGRNSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRNSub_RefPoSubId",
                table: "PurchaseGRNSub",
                column: "RefPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoice_CurrId",
                table: "PurchaseInvoice",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoice_ShipAddrsId",
                table: "PurchaseInvoice",
                column: "ShipAddrsId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoice_VendorCode",
                table: "PurchaseInvoice",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceSub_CostId",
                table: "PurchaseInvoiceSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceSub_InvId",
                table: "PurchaseInvoiceSub",
                column: "InvId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceSub_ItemId",
                table: "PurchaseInvoiceSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceSub_RefSCNSubId",
                table: "PurchaseInvoiceSub",
                column: "RefSCNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCN_AddStoreId",
                table: "PurchaseSCN",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCN_StoreIssId",
                table: "PurchaseSCN",
                column: "StoreIssId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCN_VendorCode",
                table: "PurchaseSCN",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCNSub_CostId",
                table: "PurchaseSCNSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCNSub_ItemId",
                table: "PurchaseSCNSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCNSub_RefGRNSubId",
                table: "PurchaseSCNSub",
                column: "RefGRNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCNSub_SCNId",
                table: "PurchaseSCNSub",
                column: "SCNId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseInvoiceSub");

            migrationBuilder.DropTable(
                name: "PurchaseInvoice");

            migrationBuilder.DropTable(
                name: "PurchaseSCNSub");

            migrationBuilder.DropTable(
                name: "PurchaseGRNSub");

            migrationBuilder.DropTable(
                name: "PurchaseSCN");

            migrationBuilder.DropTable(
                name: "PurchaseGRN");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 79);
        }
    }
}
