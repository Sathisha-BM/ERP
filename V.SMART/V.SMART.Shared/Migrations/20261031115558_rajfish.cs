using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class rajfish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VendorCategoryCode",
                table: "Vendor",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseRowFishInvoiceSubInvSubId",
                table: "DebitNoteSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FishProductions",
                columns: table => new
                {
                    FishProductionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Plant = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProductionStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductionEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductionTally = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishProductions", x => x.FishProductionId);
                });

            migrationBuilder.CreateTable(
                name: "purchaseRowFishInvoices",
                columns: table => new
                {
                    InvId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    InvDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InvDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    IsSameAsShipping = table.Column<bool>(type: "bit", nullable: false),
                    ShipAddrsId = table.Column<int>(type: "int", nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CurrId = table.Column<int>(type: "int", nullable: false),
                    InvTally = table.Column<bool>(type: "bit", nullable: false),
                    TodayVal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvCancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CanceledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortClose = table.Column<bool>(type: "bit", nullable: false),
                    EWayNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EWayDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    SMSSent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeightSlipNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnloadingSlipNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentTerms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unloadingtime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CheckedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchaseRowFishInvoices", x => x.InvId);
                    table.ForeignKey(
                        name: "FK_purchaseRowFishInvoices_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_purchaseRowFishInvoices_VendorInDirect_ShipAddrsId",
                        column: x => x.ShipAddrsId,
                        principalTable: "VendorInDirect",
                        principalColumn: "AltVendorCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchaseRowFishInvoices_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReBaggingMixingFishMeals",
                columns: table => new
                {
                    ReBaggingMixingFishMealId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RBFMDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RBFMNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodeNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReBaggingMixingFishMeals", x => x.ReBaggingMixingFishMealId);
                });

            migrationBuilder.CreateTable(
                name: "UnitAndTankLinks",
                columns: table => new
                {
                    UnitAndTankLinkCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TankCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitAndTankLinks", x => x.UnitAndTankLinkCode);
                });

            migrationBuilder.CreateTable(
                name: "VendorCategory",
                columns: table => new
                {
                    VendorCategoryCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorCategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CategoryDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorCategory", x => x.VendorCategoryCode);
                });

            migrationBuilder.CreateTable(
                name: "FishOilProductions",
                columns: table => new
                {
                    FishOilProductionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FishProductionId = table.Column<int>(type: "int", nullable: false),
                    LotNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FishType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RawQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PlannedOilQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProducedOilQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductionOilTally = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishOilProductions", x => x.FishOilProductionId);
                    table.ForeignKey(
                        name: "FK_FishOilProductions_FishProductions_FishProductionId",
                        column: x => x.FishProductionId,
                        principalTable: "FishProductions",
                        principalColumn: "FishProductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FishProductionMaterials",
                columns: table => new
                {
                    FishProductionMaterialId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FishProductionId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    MaterialName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LotNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PlannedQty = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    UsedQty = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishProductionMaterials", x => x.FishProductionMaterialId);
                    table.ForeignKey(
                        name: "FK_FishProductionMaterials_FishProductions_FishProductionId",
                        column: x => x.FishProductionId,
                        principalTable: "FishProductions",
                        principalColumn: "FishProductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackingRow",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    RefRebaggingid = table.Column<int>(type: "int", nullable: false),
                    MaterialName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackingRow", x => x.id);
                    table.ForeignKey(
                        name: "FK_PackingRow_ReBaggingMixingFishMeals_RefRebaggingid",
                        column: x => x.RefRebaggingid,
                        principalTable: "ReBaggingMixingFishMeals",
                        principalColumn: "ReBaggingMixingFishMealId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RawFishGRNs",
                columns: table => new
                {
                    RawFishGRNCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GRNNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GRNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GRNTally = table.Column<bool>(type: "bit", nullable: false),
                    VendorCategoryCode = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VehicleNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Plant = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BillNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BillDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawFishGRNs", x => x.RawFishGRNCode);
                    table.ForeignKey(
                        name: "FK_RawFishGRNs_VendorCategory_VendorCategoryCode",
                        column: x => x.VendorCategoryCode,
                        principalTable: "VendorCategory",
                        principalColumn: "VendorCategoryCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RawFishGRNs_Vendor_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RawFishGRNAllocation",
                columns: table => new
                {
                    RawFishGRNCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefFishGRNCode = table.Column<int>(type: "int", nullable: false),
                    GRNNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GRNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VendorCategoryCode = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    Tank = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VesselRegistrationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlaceCatchingArea = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CatchingTime = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Plant = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LotNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LotDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RawFishGRNCode1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawFishGRNAllocation", x => x.RawFishGRNCode);
                    table.ForeignKey(
                        name: "FK_RawFishGRNAllocation_RawFishGRNs_RawFishGRNCode1",
                        column: x => x.RawFishGRNCode1,
                        principalTable: "RawFishGRNs",
                        principalColumn: "RawFishGRNCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawFishGRNAllocation_RawFishGRNs_RefFishGRNCode",
                        column: x => x.RefFishGRNCode,
                        principalTable: "RawFishGRNs",
                        principalColumn: "RawFishGRNCode");
                    table.ForeignKey(
                        name: "FK_RawFishGRNAllocation_VendorCategory_VendorCategoryCode",
                        column: x => x.VendorCategoryCode,
                        principalTable: "VendorCategory",
                        principalColumn: "VendorCategoryCode");
                    table.ForeignKey(
                        name: "FK_RawFishGRNAllocation_Vendor_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode");
                });

            migrationBuilder.CreateTable(
                name: "RawFishGRNAllocationSub",
                columns: table => new
                {
                    RawFishGRNSubCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RawFishGRNCode = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    InvBalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawFishGRNAllocationSub", x => x.RawFishGRNSubCode);
                    table.ForeignKey(
                        name: "FK_RawFishGRNAllocationSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RawFishGRNAllocationSub_RawFishGRNAllocation_RawFishGRNCode",
                        column: x => x.RawFishGRNCode,
                        principalTable: "RawFishGRNAllocation",
                        principalColumn: "RawFishGRNCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RawFishInspections",
                columns: table => new
                {
                    InspectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    InspectionNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vendorcode = table.Column<int>(type: "int", nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionTally = table.Column<bool>(type: "bit", nullable: false),
                    RefRawFishGRNCode = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    MainRemarks = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    CheckedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawFishInspections", x => x.InspectionId);
                    table.ForeignKey(
                        name: "FK_RawFishInspections_RawFishGRNAllocation_RefRawFishGRNCode",
                        column: x => x.RefRawFishGRNCode,
                        principalTable: "RawFishGRNAllocation",
                        principalColumn: "RawFishGRNCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RawFishInspections_Vendor_Vendorcode",
                        column: x => x.Vendorcode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchaseRowFishInvoiceSubs",
                columns: table => new
                {
                    InvSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvId = table.Column<int>(type: "int", nullable: false),
                    RawFishGRNSubCode = table.Column<int>(type: "int", nullable: true),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    LineDiscountPercent = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineDiscountAmount = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineBasicAmount = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    LineCGSTRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineSGSTRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    LineIGSTRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    CancelItemReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Count = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ICEDeducted = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BoxNos = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchaseRowFishInvoiceSubs", x => x.InvSubId);
                    table.ForeignKey(
                        name: "FK_purchaseRowFishInvoiceSubs_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_purchaseRowFishInvoiceSubs_RawFishGRNAllocationSub_RawFishGRNSubCode",
                        column: x => x.RawFishGRNSubCode,
                        principalTable: "RawFishGRNAllocationSub",
                        principalColumn: "RawFishGRNSubCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchaseRowFishInvoiceSubs_purchaseRowFishInvoices_InvId",
                        column: x => x.InvId,
                        principalTable: "purchaseRowFishInvoices",
                        principalColumn: "InvId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RawFishInspectionSubs",
                columns: table => new
                {
                    InspectionSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    AcceptQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RejectQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ReworkQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Count = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Decomposition = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Blood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Temperature = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Smell = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawFishInspectionSubs", x => x.InspectionSubId);
                    table.ForeignKey(
                        name: "FK_RawFishInspectionSubs_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RawFishInspectionSubs_RawFishInspections_InspectionId",
                        column: x => x.InspectionId,
                        principalTable: "RawFishInspections",
                        principalColumn: "InspectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FishProductionPlans",
                columns: table => new
                {
                    FishProductionPlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FishProductionId = table.Column<int>(type: "int", nullable: false),
                    RefinspectionSubid = table.Column<int>(type: "int", nullable: true),
                    LotNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VehicleNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    FishType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PlannedQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishProductionPlans", x => x.FishProductionPlanId);
                    table.ForeignKey(
                        name: "FK_FishProductionPlans_FishProductions_FishProductionId",
                        column: x => x.FishProductionId,
                        principalTable: "FishProductions",
                        principalColumn: "FishProductionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FishProductionPlans_RawFishInspectionSubs_RefinspectionSubid",
                        column: x => x.RefinspectionSubid,
                        principalTable: "RawFishInspectionSubs",
                        principalColumn: "InspectionSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FishMealProductions",
                columns: table => new
                {
                    FishMealProductionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FishProductionId = table.Column<int>(type: "int", nullable: false),
                    FishProductionPlanId = table.Column<int>(type: "int", nullable: true),
                    LotNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PlannedQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProducedQtyKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BagsProduced = table.Column<int>(type: "int", nullable: false),
                    BagWeightKg = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductionMealTally = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishMealProductions", x => x.FishMealProductionId);
                    table.ForeignKey(
                        name: "FK_FishMealProductions_FishProductionPlans_FishProductionPlanId",
                        column: x => x.FishProductionPlanId,
                        principalTable: "FishProductionPlans",
                        principalColumn: "FishProductionPlanId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FishMealProductions_FishProductions_FishProductionId",
                        column: x => x.FishProductionId,
                        principalTable: "FishProductions",
                        principalColumn: "FishProductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FishMealOilFinalAnalysisReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FARNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FARDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    refFishProductionId = table.Column<int>(type: "int", nullable: false),
                    LotNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishMealQuantityOfBags = table.Column<int>(type: "int", nullable: true),
                    FishMealMoisture = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Protein = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Fat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Ash = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FishMealPhysicalForm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishMealMouldFormation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Salmonella = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Enterobacteriaceae = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TVBN = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SandAndSilica = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Density = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FishMealOdour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishMealColour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishMealContamination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClostridiumPerfringens = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishMealAnalystName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishMealDecision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilQuantityOfBags = table.Column<int>(type: "int", nullable: true),
                    ProcessingPlant = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilMoisture = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FFA = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IodineValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PeroxideValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Saponificationvalue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OilTransferredto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilTVBN = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FishOilSandAndSilica = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FishOilMouldFormation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilPhysicalForm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilOdour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilColour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilContamination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilAnalystName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FishOilDecision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FishMealOilFinalAnalysisReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FishMealOilFinalAnalysisReports_FishMealProductions_refFishProductionId",
                        column: x => x.refFishProductionId,
                        principalTable: "FishMealProductions",
                        principalColumn: "FishMealProductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReBaggingMixingFishMealSubs",
                columns: table => new
                {
                    ReBaggingMixingFishMealSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReBaggingMixingFishMealId = table.Column<int>(type: "int", nullable: false),
                    RawFishGRNSubCode = table.Column<int>(type: "int", nullable: false),
                    LotNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvailableBags = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SelectedBags = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReBaggingMixingFishMealSubs", x => x.ReBaggingMixingFishMealSubId);
                    table.ForeignKey(
                        name: "FK_ReBaggingMixingFishMealSubs_FishMealOilFinalAnalysisReports_RawFishGRNSubCode",
                        column: x => x.RawFishGRNSubCode,
                        principalTable: "FishMealOilFinalAnalysisReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReBaggingMixingFishMealSubs_ReBaggingMixingFishMeals_ReBaggingMixingFishMealId",
                        column: x => x.ReBaggingMixingFishMealId,
                        principalTable: "ReBaggingMixingFishMeals",
                        principalColumn: "ReBaggingMixingFishMealId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { 46, "When this setting is enabled, RajFishmeal & Oil Compamy Working Flow And Screens will be Work", "RajFish", false, "RawFishGRN", "Enable Setting Based on RajFish Working Flow" });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "Navigation", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 180, false, "VendorCategoryList", 180, "VendorCategory" },
                    { 181, false, "UnitandTankLinkList", 181, "UnitAndTankLink" },
                    { 182, false, "RawFishGRNList", 182, "RawFishGRN" },
                    { 183, false, "rawfishinspectionlist", 183, "RawFishInspection" },
                    { 184, false, "RowFishInvoiceList", 184, "RawFishInvoice" },
                    { 185, false, "FishMealOilFinalAnalysisReportList", 185, "FishMealOilFinalAnalysisReport" },
                    { 186, false, "ReBaggingMixingFishMealList", 186, "ReBaggingMixingFishMeal" },
                    { 187, false, "fish-production", 187, "FishProduction" },
                    { 188, false, "RawFishGRNAllocationList", 188, "RawFishGRNAllocation" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vendor_VendorCategoryCode",
                table: "Vendor",
                column: "VendorCategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNoteSub_PurchaseRowFishInvoiceSubInvSubId",
                table: "DebitNoteSub",
                column: "PurchaseRowFishInvoiceSubInvSubId");

            migrationBuilder.CreateIndex(
                name: "IX_FishMealOilFinalAnalysisReports_refFishProductionId",
                table: "FishMealOilFinalAnalysisReports",
                column: "refFishProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_FishMealProductions_FishProductionId",
                table: "FishMealProductions",
                column: "FishProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_FishMealProductions_FishProductionPlanId",
                table: "FishMealProductions",
                column: "FishProductionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_FishOilProductions_FishProductionId",
                table: "FishOilProductions",
                column: "FishProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_FishProductionMaterials_FishProductionId",
                table: "FishProductionMaterials",
                column: "FishProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_FishProductionPlans_FishProductionId",
                table: "FishProductionPlans",
                column: "FishProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_FishProductionPlans_RefinspectionSubid",
                table: "FishProductionPlans",
                column: "RefinspectionSubid");

            migrationBuilder.CreateIndex(
                name: "IX_PackingRow_RefRebaggingid",
                table: "PackingRow",
                column: "RefRebaggingid");

            migrationBuilder.CreateIndex(
                name: "IX_purchaseRowFishInvoices_CurrId",
                table: "purchaseRowFishInvoices",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_purchaseRowFishInvoices_ShipAddrsId",
                table: "purchaseRowFishInvoices",
                column: "ShipAddrsId");

            migrationBuilder.CreateIndex(
                name: "IX_purchaseRowFishInvoices_VendorCode",
                table: "purchaseRowFishInvoices",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_purchaseRowFishInvoiceSubs_InvId",
                table: "purchaseRowFishInvoiceSubs",
                column: "InvId");

            migrationBuilder.CreateIndex(
                name: "IX_purchaseRowFishInvoiceSubs_ItemId",
                table: "purchaseRowFishInvoiceSubs",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_purchaseRowFishInvoiceSubs_RawFishGRNSubCode",
                table: "purchaseRowFishInvoiceSubs",
                column: "RawFishGRNSubCode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNAllocation_RawFishGRNCode1",
                table: "RawFishGRNAllocation",
                column: "RawFishGRNCode1");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNAllocation_RefFishGRNCode",
                table: "RawFishGRNAllocation",
                column: "RefFishGRNCode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNAllocation_SupplierId",
                table: "RawFishGRNAllocation",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNAllocation_VendorCategoryCode",
                table: "RawFishGRNAllocation",
                column: "VendorCategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNAllocationSub_ItemId",
                table: "RawFishGRNAllocationSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNAllocationSub_RawFishGRNCode",
                table: "RawFishGRNAllocationSub",
                column: "RawFishGRNCode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNs_SupplierId",
                table: "RawFishGRNs",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishGRNs_VendorCategoryCode",
                table: "RawFishGRNs",
                column: "VendorCategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishInspections_RefRawFishGRNCode",
                table: "RawFishInspections",
                column: "RefRawFishGRNCode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishInspections_Vendorcode",
                table: "RawFishInspections",
                column: "Vendorcode");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishInspectionSubs_InspectionId",
                table: "RawFishInspectionSubs",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_RawFishInspectionSubs_ItemId",
                table: "RawFishInspectionSubs",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ReBaggingMixingFishMealSubs_RawFishGRNSubCode",
                table: "ReBaggingMixingFishMealSubs",
                column: "RawFishGRNSubCode");

            migrationBuilder.CreateIndex(
                name: "IX_ReBaggingMixingFishMealSubs_ReBaggingMixingFishMealId",
                table: "ReBaggingMixingFishMealSubs",
                column: "ReBaggingMixingFishMealId");

            migrationBuilder.AddForeignKey(
                name: "FK_DebitNoteSub_purchaseRowFishInvoiceSubs_PurchaseRowFishInvoiceSubInvSubId",
                table: "DebitNoteSub",
                column: "PurchaseRowFishInvoiceSubInvSubId",
                principalTable: "purchaseRowFishInvoiceSubs",
                principalColumn: "InvSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendor_VendorCategory_VendorCategoryCode",
                table: "Vendor",
                column: "VendorCategoryCode",
                principalTable: "VendorCategory",
                principalColumn: "VendorCategoryCode",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DebitNoteSub_purchaseRowFishInvoiceSubs_PurchaseRowFishInvoiceSubInvSubId",
                table: "DebitNoteSub");

            migrationBuilder.DropForeignKey(
                name: "FK_Vendor_VendorCategory_VendorCategoryCode",
                table: "Vendor");

            migrationBuilder.DropTable(
                name: "FishOilProductions");

            migrationBuilder.DropTable(
                name: "FishProductionMaterials");

            migrationBuilder.DropTable(
                name: "PackingRow");

            migrationBuilder.DropTable(
                name: "purchaseRowFishInvoiceSubs");

            migrationBuilder.DropTable(
                name: "ReBaggingMixingFishMealSubs");

            migrationBuilder.DropTable(
                name: "UnitAndTankLinks");

            migrationBuilder.DropTable(
                name: "RawFishGRNAllocationSub");

            migrationBuilder.DropTable(
                name: "purchaseRowFishInvoices");

            migrationBuilder.DropTable(
                name: "FishMealOilFinalAnalysisReports");

            migrationBuilder.DropTable(
                name: "ReBaggingMixingFishMeals");

            migrationBuilder.DropTable(
                name: "FishMealProductions");

            migrationBuilder.DropTable(
                name: "FishProductionPlans");

            migrationBuilder.DropTable(
                name: "FishProductions");

            migrationBuilder.DropTable(
                name: "RawFishInspectionSubs");

            migrationBuilder.DropTable(
                name: "RawFishInspections");

            migrationBuilder.DropTable(
                name: "RawFishGRNAllocation");

            migrationBuilder.DropTable(
                name: "RawFishGRNs");

            migrationBuilder.DropTable(
                name: "VendorCategory");

            migrationBuilder.DropIndex(
                name: "IX_Vendor_VendorCategoryCode",
                table: "Vendor");

            migrationBuilder.DropIndex(
                name: "IX_DebitNoteSub_PurchaseRowFishInvoiceSubInvSubId",
                table: "DebitNoteSub");

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DropColumn(
                name: "VendorCategoryCode",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "PurchaseRowFishInvoiceSubInvSubId",
                table: "DebitNoteSub");
        }
    }
}
