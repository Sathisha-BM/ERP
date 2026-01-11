using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingScreensToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchaseSub_CostCenter_CostCenterId",
                table: "EnquiryPurchaseSub");

            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchaseSub_EnquiryPurchase_EnquiryId",
                table: "EnquiryPurchaseSub");

            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchaseSub_Item_ItemId",
                table: "EnquiryPurchaseSub");

            migrationBuilder.DropForeignKey(
                name: "FK_Vendor_Currency_CurrId",
                table: "Vendor");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnquiryPurchaseSub",
                table: "EnquiryPurchaseSub");

            migrationBuilder.RenameTable(
                name: "EnquiryPurchaseSub",
                newName: "EnquiryPurchasesub");

            migrationBuilder.RenameIndex(
                name: "IX_EnquiryPurchaseSub_ItemId",
                table: "EnquiryPurchasesub",
                newName: "IX_EnquiryPurchasesub_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_EnquiryPurchaseSub_EnquiryId",
                table: "EnquiryPurchasesub",
                newName: "IX_EnquiryPurchasesub_EnquiryId");

            migrationBuilder.RenameIndex(
                name: "IX_EnquiryPurchaseSub_CostCenterId",
                table: "EnquiryPurchasesub",
                newName: "IX_EnquiryPurchasesub_CostCenterId");

            migrationBuilder.AddColumn<string>(
                name: "CancellationRemarksItem",
                table: "EnquiryPurchasesub",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ItemCancel",
                table: "EnquiryPurchasesub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CancellationRemarks",
                table: "EnquiryPurchase",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EnquiryShortClose",
                table: "EnquiryPurchase",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnquiryPurchasesub",
                table: "EnquiryPurchasesub",
                column: "EnquirySubId");

            migrationBuilder.CreateTable(
                name: "EnquiryPurchaseVendor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnquiryId = table.Column<int>(type: "int", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnquiryShortClose = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnquiryPurchaseVendor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchaseVendor_EnquiryPurchase_EnquiryId",
                        column: x => x.EnquiryId,
                        principalTable: "EnquiryPurchase",
                        principalColumn: "EnquiryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchaseVendor_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EnquiryPurchaseVendorSub",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnquiryId = table.Column<int>(type: "int", nullable: false),
                    EnquirySubId = table.Column<int>(type: "int", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnquiryPurchaseVendorSub", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnquiryPurchaseVendorSub_EnquiryPurchase_EnquiryId",
                        column: x => x.EnquiryId,
                        principalTable: "EnquiryPurchase",
                        principalColumn: "EnquiryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseQuote",
                columns: table => new
                {
                    QuoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchOrSub = table.Column<bool>(type: "bit", nullable: false),
                    QuoteNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuoteDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuoteDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    KindOfAttention = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSameAsShipping = table.Column<bool>(type: "bit", nullable: false),
                    ShipAddrsId = table.Column<int>(type: "int", nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: true),
                    MainRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrId = table.Column<int>(type: "int", nullable: false),
                    TodayVal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TermsId = table.Column<int>(type: "int", nullable: true),
                    QuoteShortClose = table.Column<bool>(type: "bit", nullable: false),
                    QuotationTally = table.Column<bool>(type: "bit", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsItemWiseDiscAmtOrPerReq = table.Column<bool>(type: "bit", nullable: false),
                    DiscAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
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
                    TCSAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
                    TCSPercent = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TCSAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalTaxable = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsRoundOffEnabled = table.Column<bool>(type: "bit", nullable: false),
                    RoundOff = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseQuote", x => x.QuoteId);
                    table.ForeignKey(
                        name: "FK_PurchaseQuote_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseQuote_TermsAndConditions_TermsId",
                        column: x => x.TermsId,
                        principalTable: "TermsAndConditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseQuote_VendorInDirect_ShipAddrsId",
                        column: x => x.ShipAddrsId,
                        principalTable: "VendorInDirect",
                        principalColumn: "AltVendorCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseQuote_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchPo",
                columns: table => new
                {
                    PoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchORSubCon = table.Column<bool>(type: "bit", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    KindOfAttention = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSameAsShipping = table.Column<bool>(type: "bit", nullable: false),
                    ShipAddrsId = table.Column<int>(type: "int", nullable: true),
                    CurrId = table.Column<int>(type: "int", nullable: true),
                    TodayVal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    PoTypeId = table.Column<int>(type: "int", nullable: true),
                    Prefix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PONo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RevisionNo = table.Column<int>(type: "int", nullable: true),
                    IsRevision = table.Column<bool>(type: "bit", nullable: false),
                    RefRevisonPoid = table.Column<int>(type: "int", nullable: true),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PODate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PODateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    PayTerms = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DeliveryTerms = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MainRemark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TermsId = table.Column<int>(type: "int", nullable: true),
                    isRejTrackReq = table.Column<bool>(type: "bit", nullable: false),
                    IsOpenPO = table.Column<bool>(type: "bit", nullable: false),
                    PoTally = table.Column<bool>(type: "bit", nullable: false),
                    PoCancl = table.Column<bool>(type: "bit", nullable: false),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejAndRet = table.Column<bool>(type: "bit", nullable: false),
                    PurchPoShortClose = table.Column<bool>(type: "bit", nullable: false),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsItemWiseDiscAmtOrPerReq = table.Column<bool>(type: "bit", nullable: false),
                    DiscAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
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
                    TCSAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
                    TCSPercent = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TCSAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalTaxable = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsRoundOffEnabled = table.Column<bool>(type: "bit", nullable: false),
                    RoundOff = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdvacewithOutTax = table.Column<bool>(type: "bit", nullable: false),
                    AdvanceAmtOrPer = table.Column<bool>(type: "bit", nullable: false),
                    AdvancePercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdvanceAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdvanceAmountBal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchPo", x => x.PoId);
                    table.ForeignKey(
                        name: "FK_PurchPo_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchPo_PoType_PoTypeId",
                        column: x => x.PoTypeId,
                        principalTable: "PoType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchPo_TermsAndConditions_TermsId",
                        column: x => x.TermsId,
                        principalTable: "TermsAndConditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchPo_VendorInDirect_ShipAddrsId",
                        column: x => x.ShipAddrsId,
                        principalTable: "VendorInDirect",
                        principalColumn: "AltVendorCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchPo_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseQuoteSub",
                columns: table => new
                {
                    QuoteSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuoteId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    QuoteTally = table.Column<bool>(type: "bit", nullable: false),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    ItemCancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LineDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LineDiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LineBasicAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineCGSTRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LineSGSTRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LineIGSTRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefEnqSubId = table.Column<int>(type: "int", nullable: false),
                    RefEnqNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefEnqDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseQuoteSub", x => x.QuoteSubId);
                    table.ForeignKey(
                        name: "FK_PurchaseQuoteSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseQuoteSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseQuoteSub_PurchaseQuote_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "PurchaseQuote",
                        principalColumn: "QuoteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchPoSub",
                columns: table => new
                {
                    PoSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    RefQuoteSubId = table.Column<int>(type: "int", nullable: true),
                    RefQuoteNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefQuoteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefMReqNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefMReqDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefMReqSubId = table.Column<int>(type: "int", nullable: true),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    LineGross = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    LineDiscountPercent = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineDiscountAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    LineBasicAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    LineCGSTRate = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    LineSGSTRate = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    LineIGSTRate = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsAnnexure = table.Column<bool>(type: "bit", nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CancellationRemarksItem = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchPoSub", x => x.PoSubId);
                    table.ForeignKey(
                        name: "FK_PurchPoSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchPoSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchPoSub_MaterialReqSub_RefMReqSubId",
                        column: x => x.RefMReqSubId,
                        principalTable: "MaterialReqSub",
                        principalColumn: "MreqSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchPoSub_PurchPo_PoId",
                        column: x => x.PoId,
                        principalTable: "PurchPo",
                        principalColumn: "PoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchPoSub_PurchaseQuoteSub_RefQuoteSubId",
                        column: x => x.RefQuoteSubId,
                        principalTable: "PurchaseQuoteSub",
                        principalColumn: "QuoteSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 75, false, 75, "Purchase-Quotation" },
                    { 76, false, 76, "PurchaseOrder" }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 75, true, true, true, true, null, null, false, null, 75, null, null, 1 },
                    { 76, true, true, true, true, null, null, false, null, 76, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchaseVendor_EnquiryId",
                table: "EnquiryPurchaseVendor",
                column: "EnquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchaseVendor_VendorCode",
                table: "EnquiryPurchaseVendor",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_EnquiryPurchaseVendorSub_EnquiryId",
                table: "EnquiryPurchaseVendorSub",
                column: "EnquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuote_CurrId",
                table: "PurchaseQuote",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuote_ShipAddrsId",
                table: "PurchaseQuote",
                column: "ShipAddrsId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuote_TermsId",
                table: "PurchaseQuote",
                column: "TermsId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuote_VendorCode",
                table: "PurchaseQuote",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuoteSub_CostId",
                table: "PurchaseQuoteSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuoteSub_ItemId",
                table: "PurchaseQuoteSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseQuoteSub_QuoteId",
                table: "PurchaseQuoteSub",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPo_CurrId",
                table: "PurchPo",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPo_PoTypeId",
                table: "PurchPo",
                column: "PoTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPo_ShipAddrsId",
                table: "PurchPo",
                column: "ShipAddrsId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPo_TermsId",
                table: "PurchPo",
                column: "TermsId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPo_VendorCode",
                table: "PurchPo",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_CostId",
                table: "PurchPoSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_ItemId",
                table: "PurchPoSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_PoId",
                table: "PurchPoSub",
                column: "PoId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_RefMReqSubId",
                table: "PurchPoSub",
                column: "RefMReqSubId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchPoSub_RefQuoteSubId",
                table: "PurchPoSub",
                column: "RefQuoteSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchasesub_CostCenter_CostCenterId",
                table: "EnquiryPurchasesub",
                column: "CostCenterId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchasesub_EnquiryPurchase_EnquiryId",
                table: "EnquiryPurchasesub",
                column: "EnquiryId",
                principalTable: "EnquiryPurchase",
                principalColumn: "EnquiryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchasesub_Item_ItemId",
                table: "EnquiryPurchasesub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendor_Currency_CurrId",
                table: "Vendor",
                column: "CurrId",
                principalTable: "Currency",
                principalColumn: "CurrId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchasesub_CostCenter_CostCenterId",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchasesub_EnquiryPurchase_EnquiryId",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropForeignKey(
                name: "FK_EnquiryPurchasesub_Item_ItemId",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropForeignKey(
                name: "FK_Vendor_Currency_CurrId",
                table: "Vendor");

            migrationBuilder.DropTable(
                name: "EnquiryPurchaseVendor");

            migrationBuilder.DropTable(
                name: "EnquiryPurchaseVendorSub");

            migrationBuilder.DropTable(
                name: "PurchPoSub");

            migrationBuilder.DropTable(
                name: "PurchPo");

            migrationBuilder.DropTable(
                name: "PurchaseQuoteSub");

            migrationBuilder.DropTable(
                name: "PurchaseQuote");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnquiryPurchasesub",
                table: "EnquiryPurchasesub");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DropColumn(
                name: "CancellationRemarksItem",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropColumn(
                name: "ItemCancel",
                table: "EnquiryPurchasesub");

            migrationBuilder.DropColumn(
                name: "CancellationRemarks",
                table: "EnquiryPurchase");

            migrationBuilder.DropColumn(
                name: "EnquiryShortClose",
                table: "EnquiryPurchase");

            migrationBuilder.RenameTable(
                name: "EnquiryPurchasesub",
                newName: "EnquiryPurchaseSub");

            migrationBuilder.RenameIndex(
                name: "IX_EnquiryPurchasesub_ItemId",
                table: "EnquiryPurchaseSub",
                newName: "IX_EnquiryPurchaseSub_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_EnquiryPurchasesub_EnquiryId",
                table: "EnquiryPurchaseSub",
                newName: "IX_EnquiryPurchaseSub_EnquiryId");

            migrationBuilder.RenameIndex(
                name: "IX_EnquiryPurchasesub_CostCenterId",
                table: "EnquiryPurchaseSub",
                newName: "IX_EnquiryPurchaseSub_CostCenterId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnquiryPurchaseSub",
                table: "EnquiryPurchaseSub",
                column: "EnquirySubId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchaseSub_CostCenter_CostCenterId",
                table: "EnquiryPurchaseSub",
                column: "CostCenterId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchaseSub_EnquiryPurchase_EnquiryId",
                table: "EnquiryPurchaseSub",
                column: "EnquiryId",
                principalTable: "EnquiryPurchase",
                principalColumn: "EnquiryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EnquiryPurchaseSub_Item_ItemId",
                table: "EnquiryPurchaseSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendor_Currency_CurrId",
                table: "Vendor",
                column: "CurrId",
                principalTable: "Currency",
                principalColumn: "CurrId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
