using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class multiflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSignRequired",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "SignatureImage",
                table: "Users",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignatureImageContentType",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignatureImageFileName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMultiMachineEnable",
                table: "RouteCardSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Vendorcode",
                table: "ItemCustomerAssign",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EwayCeilingAmount",
                table: "CompanyDetails",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProcessFlowMultiMachine",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompId = table.Column<int>(type: "int", nullable: false),
                    ProcessFlowChartSubId = table.Column<int>(type: "int", nullable: false),
                    ProcId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    Program = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CycleTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    SettingTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessFlowMultiMachine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessFlowMultiMachine_CompMaster_CompId",
                        column: x => x.CompId,
                        principalTable: "CompMaster",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessFlowMultiMachine_Machine_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "MachineId");
                    table.ForeignKey(
                        name: "FK_ProcessFlowMultiMachine_ProcessFlowChart_ProcessFlowChartSubId",
                        column: x => x.ProcessFlowChartSubId,
                        principalTable: "ProcessFlowChart",
                        principalColumn: "SubId");
                    table.ForeignKey(
                        name: "FK_ProcessFlowMultiMachine_Process_ProcId",
                        column: x => x.ProcId,
                        principalTable: "Process",
                        principalColumn: "ProcessId");
                });

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { 43, "When enabled, it can be submitted for approval once the next process is completed for PurchasePo.", "Approval", false, "Authorization", "Approval" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "IsSignRequired", "SignatureImage", "SignatureImageContentType", "SignatureImageFileName" },
                values: new object[] { false, null, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_ItemCustomerAssign_Vendorcode",
                table: "ItemCustomerAssign",
                column: "Vendorcode");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowMultiMachine_CompId",
                table: "ProcessFlowMultiMachine",
                column: "CompId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowMultiMachine_MachineId",
                table: "ProcessFlowMultiMachine",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowMultiMachine_ProcessFlowChartSubId",
                table: "ProcessFlowMultiMachine",
                column: "ProcessFlowChartSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowMultiMachine_ProcId",
                table: "ProcessFlowMultiMachine",
                column: "ProcId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCustomerAssign_Vendor_Vendorcode",
                table: "ItemCustomerAssign",
                column: "Vendorcode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCustomerAssign_Vendor_Vendorcode",
                table: "ItemCustomerAssign");

            migrationBuilder.DropTable(
                name: "ProcessFlowMultiMachine");

            migrationBuilder.DropIndex(
                name: "IX_ItemCustomerAssign_Vendorcode",
                table: "ItemCustomerAssign");

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DropColumn(
                name: "IsSignRequired",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SignatureImage",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SignatureImageContentType",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SignatureImageFileName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsMultiMachineEnable",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "Vendorcode",
                table: "ItemCustomerAssign");

            migrationBuilder.DropColumn(
                name: "EwayCeilingAmount",
                table: "CompanyDetails");
        }
    }
}
