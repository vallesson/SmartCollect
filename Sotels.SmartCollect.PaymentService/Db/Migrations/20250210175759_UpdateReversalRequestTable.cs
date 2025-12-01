using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.PaymentService.Db.Migrations
{
    public partial class UpdateReversalRequestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Approbator",
                table: "ReversalRequest",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "Approvaldate",
                table: "ReversalRequest",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Documentcontent",
                table: "ReversalRequest",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "Documentname",
                table: "ReversalRequest",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsMobileMoney",
                table: "ReversalRequest",
                type: "boolean",
                nullable: true,
                defaultValueSql: "true");

            migrationBuilder.AddColumn<int>(
                name: "ReversalMethod",
                table: "ReversalRequest",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Reversed",
                table: "ReversalRequest",
                type: "boolean",
                nullable: true,
                defaultValueSql: "false");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Approbator",
                table: "ReversalRequest");

            migrationBuilder.DropColumn(
                name: "Approvaldate",
                table: "ReversalRequest");

            migrationBuilder.DropColumn(
                name: "Documentcontent",
                table: "ReversalRequest");

            migrationBuilder.DropColumn(
                name: "Documentname",
                table: "ReversalRequest");

            migrationBuilder.DropColumn(
                name: "IsMobileMoney",
                table: "ReversalRequest");

            migrationBuilder.DropColumn(
                name: "ReversalMethod",
                table: "ReversalRequest");

            migrationBuilder.DropColumn(
                name: "Reversed",
                table: "ReversalRequest");
        }
    }
}
