using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MakeNullableAsProcessId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProcessId",
                table: "AssemblyModify",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModify_ProcessId",
                table: "AssemblyModify",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyModify_Process_ProcessId",
                table: "AssemblyModify",
                column: "ProcessId",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyModify_Process_ProcessId",
                table: "AssemblyModify");

            migrationBuilder.DropIndex(
                name: "IX_AssemblyModify_ProcessId",
                table: "AssemblyModify");

            migrationBuilder.AlterColumn<int>(
                name: "ProcessId",
                table: "AssemblyModify",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
