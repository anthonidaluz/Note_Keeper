using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoteKeeper.Infraestrutura.Orm.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaOrganizacaoDoQuadro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categorias_Titulo",
                table: "Categorias");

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

            // Posições iniciais seguem a ordem que o usuário já via: notas por prioridade (alta primeiro)
            // e data (mais recente primeiro) em cada coluna; colunas pelo título.
            migrationBuilder.Sql("""
                WITH Ordem AS (
                    SELECT nc.NotaId, nc.CategoriaId,
                           ROW_NUMBER() OVER (PARTITION BY nc.CategoriaId ORDER BY n.Prioridade DESC, n.DataCriacao DESC) - 1 AS Posicao
                    FROM NotaCategoria nc INNER JOIN Notas n ON n.Id = nc.NotaId)
                UPDATE nc SET nc.Posicao = o.Posicao
                FROM NotaCategoria nc INNER JOIN Ordem o ON o.NotaId = nc.NotaId AND o.CategoriaId = nc.CategoriaId;
                """);

            migrationBuilder.Sql("""
                WITH Ordem AS (
                    SELECT Id, ROW_NUMBER() OVER (ORDER BY Prioridade DESC, DataCriacao DESC) - 1 AS Posicao FROM Notas)
                UPDATE n SET n.PosicaoSemCategoria = o.Posicao FROM Notas n INNER JOIN Ordem o ON o.Id = n.Id;
                """);

            migrationBuilder.Sql("""
                WITH Ordem AS (
                    SELECT Id, ROW_NUMBER() OVER (ORDER BY Titulo) - 1 AS Posicao FROM Categorias)
                UPDATE c SET c.Posicao = o.Posicao FROM Categorias c INNER JOIN Ordem o ON o.Id = c.Id;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Titulo",
                table: "Categorias",
                column: "Titulo",
                unique: true,
                filter: "[Titulo] <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categorias_Titulo",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "PosicaoSemCategoria",
                table: "Notas");

            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "NotaCategoria");

            migrationBuilder.DropColumn(
                name: "Posicao",
                table: "Categorias");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Titulo",
                table: "Categorias",
                column: "Titulo",
                unique: true);
        }
    }
}
