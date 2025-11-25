using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddParentJobIdtob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentJobId",
                table: "JobOrder",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobOrder_ParentJobId",
                table: "JobOrder",
                column: "ParentJobId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobOrder_JobOrder_ParentJobId",
                table: "JobOrder",
                column: "ParentJobId",
                principalTable: "JobOrder",
                principalColumn: "JobId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobOrder_JobOrder_ParentJobId",
                table: "JobOrder");

            migrationBuilder.DropIndex(
                name: "IX_JobOrder_ParentJobId",
                table: "JobOrder");

            migrationBuilder.DropColumn(
                name: "ParentJobId",
                table: "JobOrder");
        }
    }
}
