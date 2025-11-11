using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionReturnGRNAndSubTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionReturnAssy",
                columns: table => new
                {
                    ReturnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MainRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddStoreId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReturnAssy", x => x.ReturnId);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssy_Stores_AddStoreId",
                        column: x => x.AddStoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionReturnAssySub",
                columns: table => new
                {
                    ReturnSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    QtyReturned = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReturnAssySub", x => x.ReturnSubId);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssySub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssySub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssySub_ProductionReturnAssy_ReturnId",
                        column: x => x.ReturnId,
                        principalTable: "ProductionReturnAssy",
                        principalColumn: "ReturnId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductionReturnAssyTrack",
                columns: table => new
                {
                    TrackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefReturnId = table.Column<int>(type: "int", nullable: false),
                    RefIssueId = table.Column<int>(type: "int", nullable: true),
                    RefJobOrderId = table.Column<int>(type: "int", nullable: true),
                    RefIssueSubId = table.Column<int>(type: "int", nullable: true),
                    ReturnQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReturnAssyTrack", x => x.TrackId);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssyTrack_JobOrder_RefJobOrderId",
                        column: x => x.RefJobOrderId,
                        principalTable: "JobOrder",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssyTrack_ProductionIssueAssySub_RefIssueSubId",
                        column: x => x.RefIssueSubId,
                        principalTable: "ProductionIssueAssySub",
                        principalColumn: "IssueSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssyTrack_ProductionIssueAssy_RefIssueId",
                        column: x => x.RefIssueId,
                        principalTable: "ProductionIssueAssy",
                        principalColumn: "IssueId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnAssyTrack_ProductionReturnAssy_RefReturnId",
                        column: x => x.RefReturnId,
                        principalTable: "ProductionReturnAssy",
                        principalColumn: "ReturnId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "ScreenCode", "ScreenName" },
                values: new object[] { 55, false, 55, "ProductionReturnGrnAssy" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 55, true, true, true, true, null, null, false, null, 55, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssy_AddStoreId",
                table: "ProductionReturnAssy",
                column: "AddStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssySub_CostId",
                table: "ProductionReturnAssySub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssySub_ItemId",
                table: "ProductionReturnAssySub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssySub_ReturnId",
                table: "ProductionReturnAssySub",
                column: "ReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssyTrack_RefIssueId",
                table: "ProductionReturnAssyTrack",
                column: "RefIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssyTrack_RefIssueSubId",
                table: "ProductionReturnAssyTrack",
                column: "RefIssueSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssyTrack_RefJobOrderId",
                table: "ProductionReturnAssyTrack",
                column: "RefJobOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnAssyTrack_RefReturnId",
                table: "ProductionReturnAssyTrack",
                column: "RefReturnId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionReturnAssySub");

            migrationBuilder.DropTable(
                name: "ProductionReturnAssyTrack");

            migrationBuilder.DropTable(
                name: "ProductionReturnAssy");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 55);
        }
    }
}
