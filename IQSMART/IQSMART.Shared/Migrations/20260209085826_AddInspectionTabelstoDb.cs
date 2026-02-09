using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddInspectionTabelstoDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsNo",
                table: "ProductionLog");

            migrationBuilder.AddColumn<int>(
                name: "InspectId",
                table: "PurchaseGRNSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspectId",
                table: "ProductionReturnCompSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspectId",
                table: "ProductionReturnAssySub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspectId",
                table: "ProductionLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspectId",
                table: "MfgDcSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DefectInfo",
                columns: table => new
                {
                    DefectCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DefectName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DefectDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefectNo = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectInfo", x => x.DefectCode);
                });

            migrationBuilder.CreateTable(
                name: "FinalInspection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InspectDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InspectBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PONo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InspectData = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    TotRows = table.Column<int>(type: "int", nullable: true),
                    DcType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DCNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DcDate = table.Column<DateTime>(type: "datetime2", maxLength: 250, nullable: false),
                    RefMfgDcSubID = table.Column<int>(type: "int", nullable: true),
                    RefLabDcID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CostCenter = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InsDateNow = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcceptQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NCrDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NCRNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NCRQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RejQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReWork = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SheetSlNo = table.Column<int>(type: "int", nullable: false),
                    IsRandom = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalInspection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalInspection_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalInspection_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalInspection_MfgDcSub_RefMfgDcSubID",
                        column: x => x.RefMfgDcSubID,
                        principalTable: "MfgDcSub",
                        principalColumn: "DcSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinalInspectionRef",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    InsRefData = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    TotRows = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalInspectionRef", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalInspectionRef_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncomingInspectionRef",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    InsRefData = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    TotRows = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomingInspectionRef", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncomingInspectionRef_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncomingInspections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InspectNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InspectDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DcType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Grnno = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DCNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ProductionLogId = table.Column<long>(type: "bigint", nullable: true),
                    RefPurchaseGRNSubId = table.Column<int>(type: "int", nullable: true),
                    RefProductionAssyGRNSubId = table.Column<int>(type: "int", nullable: true),
                    RefProductionCompGRNSubId = table.Column<int>(type: "int", nullable: true),
                    DcDate = table.Column<DateTime>(type: "datetime2", maxLength: 50, nullable: true),
                    Qty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AcceptQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RejQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReWorkQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SuppId = table.Column<int>(type: "int", maxLength: 250, nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    IsRandom = table.Column<bool>(type: "bit", nullable: false),
                    InspectBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InspectionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotRows = table.Column<int>(type: "int", nullable: false),
                    CostCenter = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsDateNow = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NCrDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NCRNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NCRQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SheetSlNo = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProcessId = table.Column<int>(type: "int", nullable: true),
                    NoDimensionEntry = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomingInspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncomingInspections_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IncomingInspections_Process_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncomingInspections_ProductionLog_ProductionLogId",
                        column: x => x.ProductionLogId,
                        principalTable: "ProductionLog",
                        principalColumn: "LogId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncomingInspections_ProductionReturnAssySub_RefProductionAssyGRNSubId",
                        column: x => x.RefProductionAssyGRNSubId,
                        principalTable: "ProductionReturnAssySub",
                        principalColumn: "ReturnSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncomingInspections_ProductionReturnCompSub_RefProductionCompGRNSubId",
                        column: x => x.RefProductionCompGRNSubId,
                        principalTable: "ProductionReturnCompSub",
                        principalColumn: "ReturnSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncomingInspections_PurchaseGRNSub_RefPurchaseGRNSubId",
                        column: x => x.RefPurchaseGRNSubId,
                        principalTable: "PurchaseGRNSub",
                        principalColumn: "GRNSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InspectionRef",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    InsRefData = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    TotRows = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionRef", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionRef_Item_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectionSettings",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    settingname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SamplesPerSheet = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionSettings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "MasterInspection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InspectDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Qty = table.Column<float>(type: "real", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    StaffName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    InspectData = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    TotRows = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterInspection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterInspection_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MasterInspection_Process_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 86, false, 86, "MasterInspection" },
                    { 87, false, 87, "FinalInspection" },
                    { 88, false, 88, "IncomingInspection" },
                    { 89, false, 89, "InspectionSettings" },
                    { 90, false, 90, "DefectInfo" }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 86, true, true, true, true, null, null, false, null, 86, null, null, 1 },
                    { 87, true, true, true, true, null, null, false, null, 87, null, null, 1 },
                    { 88, true, true, true, true, null, null, false, null, 88, null, null, 1 },
                    { 89, true, true, true, true, null, null, false, null, 89, null, null, 1 },
                    { 90, true, true, true, true, null, null, false, null, 90, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseGRNSub_InspectId",
                table: "PurchaseGRNSub",
                column: "InspectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_InspectId",
                table: "ProductionReturnCompSub",
                column: "InspectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssySub_InspectId",
                table: "ProductionReturnAssySub",
                column: "InspectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLog_InspectId",
                table: "ProductionLog",
                column: "InspectId",
                unique: true,
                filter: "[InspectId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcSub_InspectId",
                table: "MfgDcSub",
                column: "InspectId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalInspection_CustId",
                table: "FinalInspection",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalInspection_ItemId",
                table: "FinalInspection",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalInspection_RefMfgDcSubID",
                table: "FinalInspection",
                column: "RefMfgDcSubID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalInspectionRef_ItemID",
                table: "FinalInspectionRef",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspectionRef_ItemID",
                table: "IncomingInspectionRef",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspections_ItemId",
                table: "IncomingInspections",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspections_ProcessId",
                table: "IncomingInspections",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspections_ProductionLogId",
                table: "IncomingInspections",
                column: "ProductionLogId");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspections_RefProductionAssyGRNSubId",
                table: "IncomingInspections",
                column: "RefProductionAssyGRNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspections_RefProductionCompGRNSubId",
                table: "IncomingInspections",
                column: "RefProductionCompGRNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_IncomingInspections_RefPurchaseGRNSubId",
                table: "IncomingInspections",
                column: "RefPurchaseGRNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionRef_ItemID",
                table: "InspectionRef",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_MasterInspection_ItemId",
                table: "MasterInspection",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterInspection_ProcessId",
                table: "MasterInspection",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_FinalInspection_InspectId",
                table: "MfgDcSub",
                column: "InspectId",
                principalTable: "FinalInspection",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionLog_IncomingInspections_InspectId",
                table: "ProductionLog",
                column: "InspectId",
                principalTable: "IncomingInspections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnAssySub_IncomingInspections_InspectId",
                table: "ProductionReturnAssySub",
                column: "InspectId",
                principalTable: "IncomingInspections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionReturnCompSub_IncomingInspections_InspectId",
                table: "ProductionReturnCompSub",
                column: "InspectId",
                principalTable: "IncomingInspections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseGRNSub_IncomingInspections_InspectId",
                table: "PurchaseGRNSub",
                column: "InspectId",
                principalTable: "IncomingInspections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_FinalInspection_InspectId",
                table: "MfgDcSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionLog_IncomingInspections_InspectId",
                table: "ProductionLog");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnAssySub_IncomingInspections_InspectId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionReturnCompSub_IncomingInspections_InspectId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseGRNSub_IncomingInspections_InspectId",
                table: "PurchaseGRNSub");

            migrationBuilder.DropTable(
                name: "DefectInfo");

            migrationBuilder.DropTable(
                name: "FinalInspection");

            migrationBuilder.DropTable(
                name: "FinalInspectionRef");

            migrationBuilder.DropTable(
                name: "IncomingInspectionRef");

            migrationBuilder.DropTable(
                name: "IncomingInspections");

            migrationBuilder.DropTable(
                name: "InspectionRef");

            migrationBuilder.DropTable(
                name: "InspectionSettings");

            migrationBuilder.DropTable(
                name: "MasterInspection");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseGRNSub_InspectId",
                table: "PurchaseGRNSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnCompSub_InspectId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionReturnAssySub_InspectId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropIndex(
                name: "IX_ProductionLog_InspectId",
                table: "ProductionLog");

            migrationBuilder.DropIndex(
                name: "IX_MfgDcSub_InspectId",
                table: "MfgDcSub");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DropColumn(
                name: "InspectId",
                table: "PurchaseGRNSub");

            migrationBuilder.DropColumn(
                name: "InspectId",
                table: "ProductionReturnCompSub");

            migrationBuilder.DropColumn(
                name: "InspectId",
                table: "ProductionReturnAssySub");

            migrationBuilder.DropColumn(
                name: "InspectId",
                table: "ProductionLog");

            migrationBuilder.DropColumn(
                name: "InspectId",
                table: "MfgDcSub");

            migrationBuilder.AddColumn<string>(
                name: "InsNo",
                table: "ProductionLog",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
