using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RechKeeper.Infraestrutura.Orm.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaOrdemManual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Posicao",
                table: "Notas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Posicao",
                table: "Categorias",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "Notas");

            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "Categorias");
        }
    }
}
