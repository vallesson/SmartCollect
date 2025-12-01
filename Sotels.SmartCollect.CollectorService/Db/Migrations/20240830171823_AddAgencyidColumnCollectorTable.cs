using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddAgencyidColumnCollectorTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "collector_fkagency",
            //    table: "collector");

            //migrationBuilder.DropIndex(
            //    name: "IX_collector_agencyid",
            //    table: "collector");

            //migrationBuilder.DropColumn(
            //    name: "agencyid",
            //    table: "collector");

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
            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18,0)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18)",
                oldPrecision: 18);

            migrationBuilder.AddColumn<Guid>(
                name: "agencyid",
                table: "collector",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_collector_agencyid",
                table: "collector",
                column: "agencyid");

            migrationBuilder.AddForeignKey(
                name: "collector_fkagency",
                table: "collector",
                column: "agencyid",
                principalTable: "agency",
                principalColumn: "agencyid");
        }
    }
}
