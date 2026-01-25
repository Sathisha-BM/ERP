using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddCancelBytoAllTheScreens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_AssmblyDef_AssmblyDefId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_CostCenter_CostCenterId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_Customer_CustomerCustId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MfgPoSub_MfgPoSubPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MfgPo_MfgPoPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_Vendor_VendorCode1",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_AssmblyDefId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_CostCenterId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_CustomerCustId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_MfgPoPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_MfgPoSubPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_VendorCode1",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "AssmblyDefId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "CostCenterId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "CustomerCustId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "MfgPoPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "MfgPoSubPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "VendorCode1",
                table: "MaterialReqSub");

            migrationBuilder.AddColumn<string>(
                name: "CancelBy",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelBy",
                table: "MfgPo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelBy",
                table: "MaterialReq",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelBy",
                table: "EnquirySales",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_CostId",
                table: "MaterialReqSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_CustId",
                table: "MaterialReqSub",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_RefBomId",
                table: "MaterialReqSub",
                column: "RefBomId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_RefPoId",
                table: "MaterialReqSub",
                column: "RefPoId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_RefPoSubId",
                table: "MaterialReqSub",
                column: "RefPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_VendorCode",
                table: "MaterialReqSub",
                column: "VendorCode");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_AssmblyDef_RefBomId",
                table: "MaterialReqSub",
                column: "RefBomId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_CostCenter_CostId",
                table: "MaterialReqSub",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_Customer_CustId",
                table: "MaterialReqSub",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MfgPoSub_RefPoSubId",
                table: "MaterialReqSub",
                column: "RefPoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MfgPo_RefPoId",
                table: "MaterialReqSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_Vendor_VendorCode",
                table: "MaterialReqSub",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_AssmblyDef_RefBomId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_CostCenter_CostId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_Customer_CustId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MfgPoSub_RefPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MfgPo_RefPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_Vendor_VendorCode",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_CostId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_CustId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_RefBomId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_RefPoId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_RefPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_VendorCode",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "CancelBy",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "CancelBy",
                table: "MfgPo");

            migrationBuilder.DropColumn(
                name: "CancelBy",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "CancelBy",
                table: "EnquirySales");

            migrationBuilder.AddColumn<int>(
                name: "AssmblyDefId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerCustId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MfgPoPoId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MfgPoSubPoSubId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VendorCode1",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_AssmblyDefId",
                table: "MaterialReqSub",
                column: "AssmblyDefId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_CostCenterId",
                table: "MaterialReqSub",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_CustomerCustId",
                table: "MaterialReqSub",
                column: "CustomerCustId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_MfgPoPoId",
                table: "MaterialReqSub",
                column: "MfgPoPoId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_MfgPoSubPoSubId",
                table: "MaterialReqSub",
                column: "MfgPoSubPoSubId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_VendorCode1",
                table: "MaterialReqSub",
                column: "VendorCode1");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_AssmblyDef_AssmblyDefId",
                table: "MaterialReqSub",
                column: "AssmblyDefId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_CostCenter_CostCenterId",
                table: "MaterialReqSub",
                column: "CostCenterId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_Customer_CustomerCustId",
                table: "MaterialReqSub",
                column: "CustomerCustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MfgPoSub_MfgPoSubPoSubId",
                table: "MaterialReqSub",
                column: "MfgPoSubPoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MfgPo_MfgPoPoId",
                table: "MaterialReqSub",
                column: "MfgPoPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_Vendor_VendorCode1",
                table: "MaterialReqSub",
                column: "VendorCode1",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
