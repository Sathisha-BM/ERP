using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSubContractTabelsToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubConDcOut",
                columns: table => new
                {
                    DcId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Prefix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DcNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    DcDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DcDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StoreIssId = table.Column<int>(type: "int", nullable: false),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DcTally = table.Column<bool>(type: "bit", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    IsSameAsShipping = table.Column<bool>(type: "bit", nullable: false),
                    ShipAddrsId = table.Column<int>(type: "int", nullable: true),
                    VehicleNo = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    ModeOfTransportId = table.Column<int>(type: "int", nullable: true),
                    TransFrom = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    TransTo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    SubSupplyType = table.Column<int>(type: "int", nullable: true),
                    SubSupplyDesc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EwayTransId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EwayTransName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EwayTransDocNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    EwayBillDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EwayBillNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DcVal = table.Column<double>(type: "float", nullable: true),
                    MainRemarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DcSign = table.Column<bool>(type: "bit", nullable: false),
                    Cancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVendor = table.Column<bool>(type: "bit", nullable: false),
                    DiffItemsOutIn = table.Column<bool>(type: "bit", nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactNumber = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    IsWithoutPoDc = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConDcOut", x => x.DcId);
                    table.ForeignKey(
                        name: "FK_SubConDcOut_Stores_StoreIssId",
                        column: x => x.StoreIssId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConDcOut_VendorInDirect_ShipAddrsId",
                        column: x => x.ShipAddrsId,
                        principalTable: "VendorInDirect",
                        principalColumn: "AltVendorCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConDcOut_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubConGRN",
                columns: table => new
                {
                    GRNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsWithoutPoDc = table.Column<bool>(type: "bit", nullable: false),
                    IsNoInspection = table.Column<bool>(type: "bit", nullable: false),
                    ManualSelection = table.Column<bool>(type: "bit", nullable: false),
                    Rejection = table.Column<bool>(type: "bit", nullable: false),
                    Return = table.Column<bool>(type: "bit", nullable: false),
                    GRNNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GRNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GRNDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ReturnBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddStoreId = table.Column<int>(type: "int", nullable: true),
                    GRNTally = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConGRN", x => x.GRNId);
                    table.ForeignKey(
                        name: "FK_SubConGRN_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRN_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubConInv",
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
                    table.PrimaryKey("PK_SubConInv", x => x.InvId);
                    table.ForeignKey(
                        name: "FK_SubConInv_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConInv_VendorInDirect_ShipAddrsId",
                        column: x => x.ShipAddrsId,
                        principalTable: "VendorInDirect",
                        principalColumn: "AltVendorCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConInv_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubConSCN",
                columns: table => new
                {
                    SCNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SCNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SCNDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    AddStoreId = table.Column<int>(type: "int", nullable: true),
                    IssueStoreId = table.Column<int>(type: "int", nullable: true),
                    SCNCancel = table.Column<bool>(type: "bit", nullable: false),
                    SCNTally = table.Column<bool>(type: "bit", nullable: false),
                    MainRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConSCN", x => x.SCNId);
                    table.ForeignKey(
                        name: "FK_SubConSCN_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConSCN_Stores_IssueStoreId",
                        column: x => x.IssueStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConSCN_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubConDcOutSub",
                columns: table => new
                {
                    DcSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    DcId = table.Column<int>(type: "int", nullable: false),
                    TransType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    ProcessCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    RcSubId = table.Column<int>(type: "int", nullable: true),
                    ProcessId = table.Column<int>(type: "int", nullable: true),
                    MachineId = table.Column<int>(type: "int", nullable: true),
                    RefPoSubId = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HeatNo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConDcOutSub", x => x.DcSubId);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_Machine_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "MachineId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_Process_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_PurchPoSub_RefPoSubId",
                        column: x => x.RefPoSubId,
                        principalTable: "PurchPoSub",
                        principalColumn: "PoSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_RouteCardSub_RcSubId",
                        column: x => x.RcSubId,
                        principalTable: "RouteCardSub",
                        principalColumn: "RCSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConDcOutSub_SubConDcOut_DcId",
                        column: x => x.DcId,
                        principalTable: "SubConDcOut",
                        principalColumn: "DcId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubConGRNSub",
                columns: table => new
                {
                    GRNSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GRNId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    TransType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    CategoryCode = table.Column<int>(type: "int", nullable: true),
                    RefDcSubId = table.Column<int>(type: "int", nullable: true),
                    RefPoSubId = table.Column<int>(type: "int", nullable: true),
                    RefRcSubId = table.Column<int>(type: "int", nullable: true),
                    ProcessId = table.Column<int>(type: "int", nullable: true),
                    MachineId = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConGRNSub", x => x.GRNSubId);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_Machine_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "MachineId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_Process_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_PurchPoSub_RefPoSubId",
                        column: x => x.RefPoSubId,
                        principalTable: "PurchPoSub",
                        principalColumn: "PoSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_RouteCardSub_RefRcSubId",
                        column: x => x.RefRcSubId,
                        principalTable: "RouteCardSub",
                        principalColumn: "RCSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_SubConDcOutSub_RefDcSubId",
                        column: x => x.RefDcSubId,
                        principalTable: "SubConDcOutSub",
                        principalColumn: "DcSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNSub_SubConGRN_GRNId",
                        column: x => x.GRNId,
                        principalTable: "SubConGRN",
                        principalColumn: "GRNId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubConGRNTrack",
                columns: table => new
                {
                    TrackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefGRNSubId = table.Column<int>(type: "int", nullable: false),
                    RefRcSubId = table.Column<int>(type: "int", nullable: true),
                    RefDCSubId = table.Column<int>(type: "int", nullable: true),
                    ItemIdIn = table.Column<int>(type: "int", nullable: true),
                    QtyIn = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemIdOut = table.Column<int>(type: "int", nullable: true),
                    QtyOut = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubConGRNGRNId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConGRNTrack", x => x.TrackId);
                    table.ForeignKey(
                        name: "FK_SubConGRNTrack_Item_ItemIdIn",
                        column: x => x.ItemIdIn,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNTrack_Item_ItemIdOut",
                        column: x => x.ItemIdOut,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNTrack_RouteCardSub_RefRcSubId",
                        column: x => x.RefRcSubId,
                        principalTable: "RouteCardSub",
                        principalColumn: "RCSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNTrack_SubConDcOutSub_RefDCSubId",
                        column: x => x.RefDCSubId,
                        principalTable: "SubConDcOutSub",
                        principalColumn: "DcSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConGRNTrack_SubConGRNSub_RefGRNSubId",
                        column: x => x.RefGRNSubId,
                        principalTable: "SubConGRNSub",
                        principalColumn: "GRNSubId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConGRNTrack_SubConGRN_SubConGRNGRNId",
                        column: x => x.SubConGRNGRNId,
                        principalTable: "SubConGRN",
                        principalColumn: "GRNId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubConSCNSub",
                columns: table => new
                {
                    SCNSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNId = table.Column<int>(type: "int", nullable: false),
                    RefGRNSubId = table.Column<int>(type: "int", nullable: true),
                    RcSubId = table.Column<int>(type: "int", nullable: true),
                    PoSubId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SubConSCNSub", x => x.SCNSubId);
                    table.ForeignKey(
                        name: "FK_SubConSCNSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConSCNSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConSCNSub_PurchPoSub_PoSubId",
                        column: x => x.PoSubId,
                        principalTable: "PurchPoSub",
                        principalColumn: "PoSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConSCNSub_RouteCardSub_RcSubId",
                        column: x => x.RcSubId,
                        principalTable: "RouteCardSub",
                        principalColumn: "RCSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConSCNSub_SubConGRNSub_RefGRNSubId",
                        column: x => x.RefGRNSubId,
                        principalTable: "SubConGRNSub",
                        principalColumn: "GRNSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConSCNSub_SubConSCN_SCNId",
                        column: x => x.SCNId,
                        principalTable: "SubConSCN",
                        principalColumn: "SCNId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubConInvSub",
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
                    ItemCancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancelItemReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubConInvSub", x => x.InvSubId);
                    table.ForeignKey(
                        name: "FK_SubConInvSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubConInvSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConInvSub_SubConInv_InvId",
                        column: x => x.InvId,
                        principalTable: "SubConInv",
                        principalColumn: "InvId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubConInvSub_SubConSCNSub_RefSCNSubId",
                        column: x => x.RefSCNSubId,
                        principalTable: "SubConSCNSub",
                        principalColumn: "SCNSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 81, false, 81, "Sub-Contract DC-Out" },
                    { 82, false, 82, "Sub-Contrect GRN" },
                    { 83, false, 83, "Sub-Contract SCN" },
                    { 84, false, 84, "Sub-Contract Invoice" }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 81, true, true, true, true, null, null, false, null, 81, null, null, 1 },
                    { 82, true, true, true, true, null, null, false, null, 82, null, null, 1 },
                    { 83, true, true, true, true, null, null, false, null, 83, null, null, 1 },
                    { 84, true, true, true, true, null, null, false, null, 84, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOut_ShipAddrsId",
                table: "SubConDcOut",
                column: "ShipAddrsId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOut_StoreIssId",
                table: "SubConDcOut",
                column: "StoreIssId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOut_VendorCode",
                table: "SubConDcOut",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_CostId",
                table: "SubConDcOutSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_DcId",
                table: "SubConDcOutSub",
                column: "DcId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_ItemId",
                table: "SubConDcOutSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_MachineId",
                table: "SubConDcOutSub",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_ProcessId",
                table: "SubConDcOutSub",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_RcSubId",
                table: "SubConDcOutSub",
                column: "RcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConDcOutSub_RefPoSubId",
                table: "SubConDcOutSub",
                column: "RefPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRN_AddStoreId",
                table: "SubConGRN",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRN_VendorCode",
                table: "SubConGRN",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_CostId",
                table: "SubConGRNSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_GRNId",
                table: "SubConGRNSub",
                column: "GRNId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_ItemId",
                table: "SubConGRNSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_MachineId",
                table: "SubConGRNSub",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_ProcessId",
                table: "SubConGRNSub",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_RefDcSubId",
                table: "SubConGRNSub",
                column: "RefDcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_RefPoSubId",
                table: "SubConGRNSub",
                column: "RefPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNSub_RefRcSubId",
                table: "SubConGRNSub",
                column: "RefRcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_ItemIdIn",
                table: "SubConGRNTrack",
                column: "ItemIdIn");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_ItemIdOut",
                table: "SubConGRNTrack",
                column: "ItemIdOut");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_RefDCSubId",
                table: "SubConGRNTrack",
                column: "RefDCSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_RefGRNSubId",
                table: "SubConGRNTrack",
                column: "RefGRNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_RefRcSubId",
                table: "SubConGRNTrack",
                column: "RefRcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_SubConGRNGRNId",
                table: "SubConGRNTrack",
                column: "SubConGRNGRNId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInv_CurrId",
                table: "SubConInv",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInv_ShipAddrsId",
                table: "SubConInv",
                column: "ShipAddrsId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInv_VendorCode",
                table: "SubConInv",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInvSub_CostId",
                table: "SubConInvSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInvSub_InvId",
                table: "SubConInvSub",
                column: "InvId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInvSub_ItemId",
                table: "SubConInvSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConInvSub_RefSCNSubId",
                table: "SubConInvSub",
                column: "RefSCNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCN_AddStoreId",
                table: "SubConSCN",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCN_IssueStoreId",
                table: "SubConSCN",
                column: "IssueStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCN_VendorCode",
                table: "SubConSCN",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCNSub_CostId",
                table: "SubConSCNSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCNSub_ItemId",
                table: "SubConSCNSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCNSub_PoSubId",
                table: "SubConSCNSub",
                column: "PoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCNSub_RcSubId",
                table: "SubConSCNSub",
                column: "RcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCNSub_RefGRNSubId",
                table: "SubConSCNSub",
                column: "RefGRNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_SubConSCNSub_SCNId",
                table: "SubConSCNSub",
                column: "SCNId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubConGRNTrack");

            migrationBuilder.DropTable(
                name: "SubConInvSub");

            migrationBuilder.DropTable(
                name: "SubConInv");

            migrationBuilder.DropTable(
                name: "SubConSCNSub");

            migrationBuilder.DropTable(
                name: "SubConGRNSub");

            migrationBuilder.DropTable(
                name: "SubConSCN");

            migrationBuilder.DropTable(
                name: "SubConDcOutSub");

            migrationBuilder.DropTable(
                name: "SubConGRN");

            migrationBuilder.DropTable(
                name: "SubConDcOut");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 84);
        }
    }
}
