using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ProductionReturnCompAndSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionReturnComp",
                columns: table => new
                {
                    ReturnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsNoInspection = table.Column<bool>(type: "bit", nullable: false),
                    Rejection = table.Column<bool>(type: "bit", nullable: false),
                    Return = table.Column<bool>(type: "bit", nullable: false),
                    ReturnNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ReturnBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddStoreId = table.Column<int>(type: "int", nullable: true),
                    ReturnTally = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReturnComp", x => x.ReturnId);
                    table.ForeignKey(
                        name: "FK_ProductionReturnComp_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionReturnCompSub",
                columns: table => new
                {
                    ReturnSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    QtyReturned = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    RefRcSubId = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ProductionReturnCompReturnId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReturnCompSub", x => x.ReturnSubId);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompSub_ProductionReturnAssy_ReturnId",
                        column: x => x.ReturnId,
                        principalTable: "ProductionReturnAssy",
                        principalColumn: "ReturnId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompSub_ProductionReturnComp_ProductionReturnCompReturnId",
                        column: x => x.ProductionReturnCompReturnId,
                        principalTable: "ProductionReturnComp",
                        principalColumn: "ReturnId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompSub_RouteCardSub_RefRcSubId",
                        column: x => x.RefRcSubId,
                        principalTable: "RouteCardSub",
                        principalColumn: "RCSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 70, false, 70, "Production Return Component" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 70, true, true, true, true, null, null, false, null, 70, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnComp_AddStoreId",
                table: "ProductionReturnComp",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_CostId",
                table: "ProductionReturnCompSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_ItemId",
                table: "ProductionReturnCompSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_ProductionReturnCompReturnId",
                table: "ProductionReturnCompSub",
                column: "ProductionReturnCompReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_RefRcSubId",
                table: "ProductionReturnCompSub",
                column: "RefRcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompSub_ReturnId",
                table: "ProductionReturnCompSub",
                column: "ReturnId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionReturnCompSub");

            migrationBuilder.DropTable(
                name: "ProductionReturnComp");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 70);
        }
    }
}
