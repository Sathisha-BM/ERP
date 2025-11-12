using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class makeFieldChnagesinProdAssyScn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ReturnTally",
                table: "ProductionReturnAssy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ProductionSCNAssy",
                columns: table => new
                {
                    SCNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SCNDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SCNDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AddStoreId = table.Column<int>(type: "int", nullable: true),
                    IssueStoreId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionSCNAssy", x => x.SCNId);
                    table.ForeignKey(
                        name: "FK_ProductionSCNAssy_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionSCNAssy_Stores_IssueStoreId",
                        column: x => x.IssueStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionSCNAssySub",
                columns: table => new
                {
                    SCNSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCNId = table.Column<int>(type: "int", nullable: false),
                    RefReturnId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    QtyRec = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    AccQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RejReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RewQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    InsNO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NCRNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionSCNAssySub", x => x.SCNSubId);
                    table.ForeignKey(
                        name: "FK_ProductionSCNAssySub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionSCNAssySub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionSCNAssySub_ProductionReturnAssy_RefReturnId",
                        column: x => x.RefReturnId,
                        principalTable: "ProductionReturnAssy",
                        principalColumn: "ReturnId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionSCNAssySub_ProductionSCNAssy_SCNId",
                        column: x => x.SCNId,
                        principalTable: "ProductionSCNAssy",
                        principalColumn: "SCNId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 56, false, 56, "ProductionSCNAssy" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 56, true, true, true, true, null, null, false, null, 56, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssy_AddStoreId",
                table: "ProductionSCNAssy",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssy_IssueStoreId",
                table: "ProductionSCNAssy",
                column: "IssueStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssySub_CostId",
                table: "ProductionSCNAssySub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssySub_ItemId",
                table: "ProductionSCNAssySub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssySub_RefReturnId",
                table: "ProductionSCNAssySub",
                column: "RefReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionSCNAssySub_SCNId",
                table: "ProductionSCNAssySub",
                column: "SCNId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionSCNAssySub");

            migrationBuilder.DropTable(
                name: "ProductionSCNAssy");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DropColumn(
                name: "ReturnTally",
                table: "ProductionReturnAssy");
        }
    }
}
