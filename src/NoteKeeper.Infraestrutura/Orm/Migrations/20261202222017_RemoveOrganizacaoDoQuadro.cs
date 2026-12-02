using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoteKeeper.Infraestrutura.Orm.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOrganizacaoDoQuadro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PosicaoSemCategoria",
                table: "Notas");

            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "NotaCategoria");

            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "Categorias");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PosicaoSemCategoria",
                table: "Notas",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Posicao",
                table: "NotaCategoria",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Posicao",
                table: "Categorias",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
