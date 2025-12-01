using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddLocalisatioColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,0)",
                oldPrecision: 18);

            migrationBuilder.AddColumn<string>(
                name: "localisation",
                table: "collector",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "localisation",
                table: "collector");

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
