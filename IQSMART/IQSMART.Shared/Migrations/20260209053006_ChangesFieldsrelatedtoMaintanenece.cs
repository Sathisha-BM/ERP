using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesFieldsrelatedtoMaintanenece : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalibrationHistory_InstrumentDetails_Id",
                table: "CalibrationHistory");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CalibrationHistory",
                newName: "InstrumentId");

            migrationBuilder.RenameColumn(
                name: "CalibrateStat",
                table: "CalibrationHistory",
                newName: "CalibrateStatus");

            migrationBuilder.RenameIndex(
                name: "IX_CalibrationHistory_Id",
                table: "CalibrationHistory",
                newName: "IX_CalibrationHistory_InstrumentId");

            migrationBuilder.AddColumn<bool>(
                name: "CalibrateCancl",
                table: "CalibrationHistory",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelDate",
                table: "CalibrationHistory",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "CalibrationHistory",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CalibrationHistory_InstrumentDetails_InstrumentId",
                table: "CalibrationHistory",
                column: "InstrumentId",
                principalTable: "InstrumentDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalibrationHistory_InstrumentDetails_InstrumentId",
                table: "CalibrationHistory");

            migrationBuilder.DropColumn(
                name: "CalibrateCancl",
                table: "CalibrationHistory");

            migrationBuilder.DropColumn(
                name: "CancelDate",
                table: "CalibrationHistory");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "CalibrationHistory");

            migrationBuilder.RenameColumn(
                name: "InstrumentId",
                table: "CalibrationHistory",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CalibrateStatus",
                table: "CalibrationHistory",
                newName: "CalibrateStat");

            migrationBuilder.RenameIndex(
                name: "IX_CalibrationHistory_InstrumentId",
                table: "CalibrationHistory",
                newName: "IX_CalibrationHistory_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CalibrationHistory_InstrumentDetails_Id",
                table: "CalibrationHistory",
                column: "Id",
                principalTable: "InstrumentDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
