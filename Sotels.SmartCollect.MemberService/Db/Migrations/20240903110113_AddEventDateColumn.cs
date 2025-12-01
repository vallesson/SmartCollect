using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.MemberService.Db.Migrations
{
    public partial class AddEventDateColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "eventDate",
                table: "collectcycle",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "eventDate",
                table: "collectcycle");
        }
    }
}
