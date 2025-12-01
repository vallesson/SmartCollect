using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddCurrencyTable : Migration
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

            migrationBuilder.CreateTable(
                name: "Currency",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Symbol = table.Column<string>(type: "character varying(126)", maxLength: 126, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("currency_pk", x => x.Code);
                });

            migrationBuilder.CreateIndex(
                name: "IX_country_currencycode",
                table: "country",
                column: "currencycode");

            migrationBuilder.AddForeignKey(
                name: "countryiso_fk",
                table: "country",
                column: "currencycode",
                principalTable: "Currency",
                principalColumn: "Code");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "countryiso_fk",
                table: "country");

            migrationBuilder.DropTable(
                name: "Currency");

            migrationBuilder.DropIndex(
                name: "IX_country_currencycode",
                table: "country");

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
