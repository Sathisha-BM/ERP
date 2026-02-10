using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddDcInvAndExpInvTabelsToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quotetally",
                table: "MfgInvSub");

            migrationBuilder.DropColumn(
                name: "Quotetally",
                table: "ExpInvSub");

            migrationBuilder.AddColumn<decimal>(
                name: "RejectBalQty",
                table: "PurchaseSCNSub",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "MfgInvSub",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ItemCancelReason",
                table: "MfgInvSub",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RcSubIds",
                table: "MfgInvSub",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "MfgInv",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Prefix",
                table: "MfgInv",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MainRemark",
                table: "MfgInv",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KindOfAttention",
                table: "MfgInv",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InvNo",
                table: "MfgInv",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CancelReason",
                table: "MfgInv",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "MfgInv",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "DcCumInv",
                table: "MfgInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryTems",
                table: "MfgInv",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverNo",
                table: "MfgInv",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EWayDate",
                table: "MfgInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EWayNo",
                table: "MfgInv",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InvTally",
                table: "MfgInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LcDate",
                table: "MfgInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LcExpiryDate",
                table: "MfgInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LcNo",
                table: "MfgInv",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayTerms",
                table: "MfgInv",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PoShortClose",
                table: "MfgInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StoreIssId",
                table: "MfgInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubSupplyDesc",
                table: "MfgInv",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubSupplyType",
                table: "MfgInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TDSAmount",
                table: "MfgInv",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TransDocNo",
                table: "MfgInv",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransFrom",
                table: "MfgInv",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransId",
                table: "MfgInv",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransName",
                table: "MfgInv",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransTo",
                table: "MfgInv",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransportMode",
                table: "MfgInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleNo",
                table: "MfgInv",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemCancelReason",
                table: "MfgDcSub",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RcSubIds",
                table: "MfgDcSub",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RefSCNSubId",
                table: "MfgDcSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejRowRemark",
                table: "MfgDcSub",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RejectQty",
                table: "MfgDcSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ReworkQty",
                table: "MfgDcSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "MfgDc",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DcShortClose",
                table: "MfgDc",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReduceInvAsPerRej",
                table: "MfgDc",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RejRemark",
                table: "MfgDc",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "ExpInvSub",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ItemCancelReason",
                table: "ExpInvSub",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackateDetails",
                table: "ExpInvSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RcSubIds",
                table: "ExpInvSub",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightPerPiece",
                table: "ExpInvSub",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "ExpInv",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Prefix",
                table: "ExpInv",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MainRemark",
                table: "ExpInv",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KindOfAttention",
                table: "ExpInv",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExpInvNo",
                table: "ExpInv",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CancelReason",
                table: "ExpInv",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "ExpInv",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CompanyType",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfDestination",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfOrigin",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DcCumInv",
                table: "ExpInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DocketNumber",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverNo",
                table: "ExpInv",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EWayDate",
                table: "ExpInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EWayNo",
                table: "ExpInv",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FinalDestination",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FlightOrVesselNo",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GoodsRemovalDate",
                table: "ExpInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossWeight",
                table: "ExpInv",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Incoterm",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InvShortClose",
                table: "ExpInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "InvTally",
                table: "ExpInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvoiceRemovalDate",
                table: "ExpInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTaxRequired",
                table: "ExpInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "NetWeight",
                table: "ExpInv",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageDetails",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlaceOfReceipt",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PortOfDischarge",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PortOfLoading",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreCarriage",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StoreIssId",
                table: "ExpInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubSupplyDesc",
                table: "ExpInv",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubSupplyType",
                table: "ExpInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TDSAmount",
                table: "ExpInv",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TransDocNo",
                table: "ExpInv",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransFrom",
                table: "ExpInv",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransId",
                table: "ExpInv",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransName",
                table: "ExpInv",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransTo",
                table: "ExpInv",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransportMode",
                table: "ExpInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransporterAddress",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransporterName",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleNo",
                table: "ExpInv",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TDSExmptdAmt",
                table: "Customer",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TDSDeductper",
                table: "Customer",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TDSBillval",
                table: "Customer",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TDS",
                table: "Customer",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "Distance",
                table: "Customer",
                type: "float",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.CreateIndex(
                name: "IX_MfgInv_StoreIssId",
                table: "MfgInv",
                column: "StoreIssId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcSub_RefSCNSubId",
                table: "MfgDcSub",
                column: "RefSCNSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpInv_StoreIssId",
                table: "ExpInv",
                column: "StoreIssId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExpInv_Stores_StoreIssId",
                table: "ExpInv",
                column: "StoreIssId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_PurchaseSCNSub_RefSCNSubId",
                table: "MfgDcSub",
                column: "RefSCNSubId",
                principalTable: "PurchaseSCNSub",
                principalColumn: "SCNSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgInv_Stores_StoreIssId",
                table: "MfgInv",
                column: "StoreIssId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExpInv_Stores_StoreIssId",
                table: "ExpInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_PurchaseSCNSub_RefSCNSubId",
                table: "MfgDcSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgInv_Stores_StoreIssId",
                table: "MfgInv");

            migrationBuilder.DropIndex(
                name: "IX_MfgInv_StoreIssId",
                table: "MfgInv");

            migrationBuilder.DropIndex(
                name: "IX_MfgDcSub_RefSCNSubId",
                table: "MfgDcSub");

            migrationBuilder.DropIndex(
                name: "IX_ExpInv_StoreIssId",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "RejectBalQty",
                table: "PurchaseSCNSub");

            migrationBuilder.DropColumn(
                name: "RcSubIds",
                table: "MfgInvSub");

            migrationBuilder.DropColumn(
                name: "Balance",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "DcCumInv",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "DeliveryTems",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "DriverNo",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "EWayDate",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "EWayNo",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "InvTally",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "LcDate",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "LcExpiryDate",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "LcNo",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "PayTerms",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "PoShortClose",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "StoreIssId",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "SubSupplyDesc",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "SubSupplyType",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TDSAmount",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TransDocNo",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TransFrom",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TransId",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TransName",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TransTo",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "TransportMode",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "VehicleNo",
                table: "MfgInv");

            migrationBuilder.DropColumn(
                name: "ItemCancelReason",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "RcSubIds",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "RefSCNSubId",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "RejRowRemark",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "RejectQty",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "ReworkQty",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "MfgDc");

            migrationBuilder.DropColumn(
                name: "DcShortClose",
                table: "MfgDc");

            migrationBuilder.DropColumn(
                name: "ReduceInvAsPerRej",
                table: "MfgDc");

            migrationBuilder.DropColumn(
                name: "RejRemark",
                table: "MfgDc");

            migrationBuilder.DropColumn(
                name: "PackateDetails",
                table: "ExpInvSub");

            migrationBuilder.DropColumn(
                name: "RcSubIds",
                table: "ExpInvSub");

            migrationBuilder.DropColumn(
                name: "WeightPerPiece",
                table: "ExpInvSub");

            migrationBuilder.DropColumn(
                name: "Balance",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "CompanyType",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "CountryOfDestination",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "CountryOfOrigin",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "DcCumInv",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "DocketNumber",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "DriverNo",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "EWayDate",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "EWayNo",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "FinalDestination",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "FlightOrVesselNo",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "GoodsRemovalDate",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "GrossWeight",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "Incoterm",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "InvShortClose",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "InvTally",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "InvoiceRemovalDate",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "IsTaxRequired",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "NetWeight",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "PackageDetails",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "PlaceOfReceipt",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "PortOfDischarge",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "PortOfLoading",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "PreCarriage",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "StoreIssId",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "SubSupplyDesc",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "SubSupplyType",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TDSAmount",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransDocNo",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransFrom",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransId",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransName",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransTo",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransportMode",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransporterAddress",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "TransporterName",
                table: "ExpInv");

            migrationBuilder.DropColumn(
                name: "VehicleNo",
                table: "ExpInv");

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "MfgInvSub",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ItemCancelReason",
                table: "MfgInvSub",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Quotetally",
                table: "MfgInvSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "MfgInv",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12);

            migrationBuilder.AlterColumn<string>(
                name: "Prefix",
                table: "MfgInv",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MainRemark",
                table: "MfgInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KindOfAttention",
                table: "MfgInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InvNo",
                table: "MfgInv",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "CancelReason",
                table: "MfgInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "ExpInvSub",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ItemCancelReason",
                table: "ExpInvSub",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Quotetally",
                table: "ExpInvSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12);

            migrationBuilder.AlterColumn<string>(
                name: "Prefix",
                table: "ExpInv",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MainRemark",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KindOfAttention",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExpInvNo",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "CancelReason",
                table: "ExpInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "TDSExmptdAmt",
                table: "Customer",
                type: "real",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AlterColumn<float>(
                name: "TDSDeductper",
                table: "Customer",
                type: "real",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AlterColumn<float>(
                name: "TDSBillval",
                table: "Customer",
                type: "real",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AlterColumn<float>(
                name: "TDS",
                table: "Customer",
                type: "real",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AlterColumn<float>(
                name: "Distance",
                table: "Customer",
                type: "real",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }
    }
}
