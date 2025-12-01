using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.MemberService.Db.Migrations
{
    public partial class AddIdentityDocumentColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "additionalIdentityDocument",
                table: "member",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "additionalIdentityDocumentName",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte[]>(
                name: "identityDocument",
                table: "member",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "identityDocumentName",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "identityDocumentReference",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "localisation",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "additionalIdentityDocument",
                table: "member");

            migrationBuilder.DropColumn(
                name: "additionalIdentityDocumentName",
                table: "member");

            migrationBuilder.DropColumn(
                name: "identityDocument",
                table: "member");

            migrationBuilder.DropColumn(
                name: "identityDocumentName",
                table: "member");

            migrationBuilder.DropColumn(
                name: "identityDocumentReference",
                table: "member");

            migrationBuilder.DropColumn(
                name: "localisation",
                table: "member");
        }
    }
}
