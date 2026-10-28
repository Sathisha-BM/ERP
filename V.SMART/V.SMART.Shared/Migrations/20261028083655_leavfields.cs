using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class leavfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HalfDayAbsent",
                table: "LeaveType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HalfDayLeave",
                table: "LeaveType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "PinCode",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(6)",
                oldMaxLength: 6);

            migrationBuilder.CreateIndex(
                name: "IX_Salary_StaffId",
                table: "Salary",
                column: "StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Salary_Staff_StaffId",
                table: "Salary",
                column: "StaffId",
                principalTable: "Staff",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salary_Staff_StaffId",
                table: "Salary");

            migrationBuilder.DropIndex(
                name: "IX_Salary_StaffId",
                table: "Salary");

            migrationBuilder.DropColumn(
                name: "HalfDayAbsent",
                table: "LeaveType");

            migrationBuilder.DropColumn(
                name: "HalfDayLeave",
                table: "LeaveType");

            migrationBuilder.AlterColumn<string>(
                name: "PinCode",
                table: "Customer",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
