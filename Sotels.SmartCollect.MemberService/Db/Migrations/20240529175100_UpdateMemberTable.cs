using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.MemberService.Db.Migrations
{
    public partial class UpdateMemberTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Ididentity",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Login",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "member",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "mustchangepass",
                table: "member",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ididentity",
                table: "member");

            migrationBuilder.DropColumn(
                name: "Login",
                table: "member");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "member");

            migrationBuilder.DropColumn(
                name: "mustchangepass",
                table: "member");
        }
    }
}
