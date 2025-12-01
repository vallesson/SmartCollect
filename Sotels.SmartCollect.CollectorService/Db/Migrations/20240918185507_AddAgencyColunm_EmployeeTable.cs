using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddAgencyColunm_EmployeeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Locationid",
                table: "employee",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Zonecode",
                table: "employee",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "agencyid",
                table: "employee",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,0)",
                oldPrecision: 18);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Locationid",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "Zonecode",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "agencyid",
                table: "employee");

            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18,0)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18)",
                oldPrecision: 18);
        }
    }
}
