using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesFieldsInToolCribIssueAndReturn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToolCribIssueSub_ToolCribIssue_TCId",
                table: "ToolCribIssueSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribIssueSub_RefTciSubId",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribReturns_DcId",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "BalQty",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "RefTciDate",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "RefTciNo",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "RejectionRemarks",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "ReworkRemarks",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "UpdateTrack",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "DcRemarks",
                table: "ToolCribReturns");

            migrationBuilder.DropColumn(
                name: "tmpStoreAddID",
                table: "ToolCribReturns");

            migrationBuilder.DropColumn(
                name: "IsCancel",
                table: "ToolCribIssue");

            migrationBuilder.DropColumn(
                name: "TCNo",
                table: "ToolCribIssue");

            migrationBuilder.DropColumn(
                name: "TCRemarks",
                table: "ToolCribIssue");

            migrationBuilder.RenameColumn(
                name: "RefTciSubId",
                table: "ToolCribReturnSubs",
                newName: "RefTCIssueSubId");

            migrationBuilder.RenameColumn(
                name: "DcId",
                table: "ToolCribReturnSubs",
                newName: "TCReturnId");

            migrationBuilder.RenameColumn(
                name: "DcSubId",
                table: "ToolCribReturnSubs",
                newName: "TCReturnSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ToolCribReturnSubs_RefTciSubId",
                table: "ToolCribReturnSubs",
                newName: "IX_ToolCribReturnSubs_RefTCIssueSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ToolCribReturnSubs_DcId",
                table: "ToolCribReturnSubs",
                newName: "IX_ToolCribReturnSubs_TCReturnId");

            migrationBuilder.RenameColumn(
                name: "DcNo",
                table: "ToolCribReturns",
                newName: "TCReturnNo");

            migrationBuilder.RenameColumn(
                name: "DcDateT",
                table: "ToolCribReturns",
                newName: "TCReturnDateNow");

            migrationBuilder.RenameColumn(
                name: "DcDate",
                table: "ToolCribReturns",
                newName: "TCReturnDate");

            migrationBuilder.RenameColumn(
                name: "DcId",
                table: "ToolCribReturns",
                newName: "TCReturnId");

            migrationBuilder.RenameColumn(
                name: "TCRowRemarks",
                table: "ToolCribIssueSub",
                newName: "Remark");

            migrationBuilder.RenameColumn(
                name: "TCId",
                table: "ToolCribIssueSub",
                newName: "TCIssueId");

            migrationBuilder.RenameColumn(
                name: "TCSubId",
                table: "ToolCribIssueSub",
                newName: "TCIssueSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ToolCribIssueSub_TCId",
                table: "ToolCribIssueSub",
                newName: "IX_ToolCribIssueSub_TCIssueId");

            migrationBuilder.RenameColumn(
                name: "TCTally",
                table: "ToolCribIssue",
                newName: "TCIssueTally");

            migrationBuilder.RenameColumn(
                name: "TCDateT",
                table: "ToolCribIssue",
                newName: "TCIssueDateNow");

            migrationBuilder.RenameColumn(
                name: "TCDate",
                table: "ToolCribIssue",
                newName: "TCIssueDate");

            migrationBuilder.RenameColumn(
                name: "ReturnCheck",
                table: "ToolCribIssue",
                newName: "IsReturn");

            migrationBuilder.RenameColumn(
                name: "TCId",
                table: "ToolCribIssue",
                newName: "TCIssueId");

            migrationBuilder.AddColumn<string>(
                name: "RejRemark",
                table: "ToolCribReturnSubs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "ToolCribReturnSubs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RewRemark",
                table: "ToolCribReturnSubs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "NoOfItems",
                table: "ToolCribReturns",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "ToolCribReturns",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FromWhom",
                table: "ToolCribReturns",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ToolCribReturns",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BreakageRemarks",
                table: "ToolCribReturns",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MainRemarks",
                table: "ToolCribReturns",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "ToolCribIssue",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "NoOfItems",
                table: "ToolCribIssue",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "ToolCribIssue",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IssuedToWhom",
                table: "ToolCribIssue",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ToolCribIssue",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ToolCribIssue",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MainRemarks",
                table: "ToolCribIssue",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TCIssueNo",
                table: "ToolCribIssue",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_ToolCribIssueSub_ToolCribIssue_TCIssueId",
                table: "ToolCribIssueSub",
                column: "TCIssueId",
                principalTable: "ToolCribIssue",
                principalColumn: "TCIssueId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribIssueSub_RefTCIssueSubId",
                table: "ToolCribReturnSubs",
                column: "RefTCIssueSubId",
                principalTable: "ToolCribIssueSub",
                principalColumn: "TCIssueSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribReturns_TCReturnId",
                table: "ToolCribReturnSubs",
                column: "TCReturnId",
                principalTable: "ToolCribReturns",
                principalColumn: "TCReturnId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToolCribIssueSub_ToolCribIssue_TCIssueId",
                table: "ToolCribIssueSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribIssueSub_RefTCIssueSubId",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribReturns_TCReturnId",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "RejRemark",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "RewRemark",
                table: "ToolCribReturnSubs");

            migrationBuilder.DropColumn(
                name: "MainRemarks",
                table: "ToolCribReturns");

            migrationBuilder.DropColumn(
                name: "MainRemarks",
                table: "ToolCribIssue");

            migrationBuilder.DropColumn(
                name: "TCIssueNo",
                table: "ToolCribIssue");

            migrationBuilder.RenameColumn(
                name: "TCReturnId",
                table: "ToolCribReturnSubs",
                newName: "DcId");

            migrationBuilder.RenameColumn(
                name: "RefTCIssueSubId",
                table: "ToolCribReturnSubs",
                newName: "RefTciSubId");

            migrationBuilder.RenameColumn(
                name: "TCReturnSubId",
                table: "ToolCribReturnSubs",
                newName: "DcSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ToolCribReturnSubs_TCReturnId",
                table: "ToolCribReturnSubs",
                newName: "IX_ToolCribReturnSubs_DcId");

            migrationBuilder.RenameIndex(
                name: "IX_ToolCribReturnSubs_RefTCIssueSubId",
                table: "ToolCribReturnSubs",
                newName: "IX_ToolCribReturnSubs_RefTciSubId");

            migrationBuilder.RenameColumn(
                name: "TCReturnNo",
                table: "ToolCribReturns",
                newName: "DcNo");

            migrationBuilder.RenameColumn(
                name: "TCReturnDateNow",
                table: "ToolCribReturns",
                newName: "DcDateT");

            migrationBuilder.RenameColumn(
                name: "TCReturnDate",
                table: "ToolCribReturns",
                newName: "DcDate");

            migrationBuilder.RenameColumn(
                name: "TCReturnId",
                table: "ToolCribReturns",
                newName: "DcId");

            migrationBuilder.RenameColumn(
                name: "TCIssueId",
                table: "ToolCribIssueSub",
                newName: "TCId");

            migrationBuilder.RenameColumn(
                name: "Remark",
                table: "ToolCribIssueSub",
                newName: "TCRowRemarks");

            migrationBuilder.RenameColumn(
                name: "TCIssueSubId",
                table: "ToolCribIssueSub",
                newName: "TCSubId");

            migrationBuilder.RenameIndex(
                name: "IX_ToolCribIssueSub_TCIssueId",
                table: "ToolCribIssueSub",
                newName: "IX_ToolCribIssueSub_TCId");

            migrationBuilder.RenameColumn(
                name: "TCIssueTally",
                table: "ToolCribIssue",
                newName: "TCTally");

            migrationBuilder.RenameColumn(
                name: "TCIssueDateNow",
                table: "ToolCribIssue",
                newName: "TCDateT");

            migrationBuilder.RenameColumn(
                name: "TCIssueDate",
                table: "ToolCribIssue",
                newName: "TCDate");

            migrationBuilder.RenameColumn(
                name: "IsReturn",
                table: "ToolCribIssue",
                newName: "ReturnCheck");

            migrationBuilder.RenameColumn(
                name: "TCIssueId",
                table: "ToolCribIssue",
                newName: "TCId");

            migrationBuilder.AddColumn<decimal>(
                name: "BalQty",
                table: "ToolCribReturnSubs",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefTciDate",
                table: "ToolCribReturnSubs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefTciNo",
                table: "ToolCribReturnSubs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionRemarks",
                table: "ToolCribReturnSubs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReworkRemarks",
                table: "ToolCribReturnSubs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdateTrack",
                table: "ToolCribReturnSubs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "NoOfItems",
                table: "ToolCribReturns",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "ToolCribReturns",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FromWhom",
                table: "ToolCribReturns",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ToolCribReturns",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BreakageRemarks",
                table: "ToolCribReturns",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DcRemarks",
                table: "ToolCribReturns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tmpStoreAddID",
                table: "ToolCribReturns",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "NoOfItems",
                table: "ToolCribIssue",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IssuedToWhom",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCancel",
                table: "ToolCribIssue",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TCNo",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TCRemarks",
                table: "ToolCribIssue",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ToolCribIssueSub_ToolCribIssue_TCId",
                table: "ToolCribIssueSub",
                column: "TCId",
                principalTable: "ToolCribIssue",
                principalColumn: "TCId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribIssueSub_RefTciSubId",
                table: "ToolCribReturnSubs",
                column: "RefTciSubId",
                principalTable: "ToolCribIssueSub",
                principalColumn: "TCSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ToolCribReturnSubs_ToolCribReturns_DcId",
                table: "ToolCribReturnSubs",
                column: "DcId",
                principalTable: "ToolCribReturns",
                principalColumn: "DcId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
