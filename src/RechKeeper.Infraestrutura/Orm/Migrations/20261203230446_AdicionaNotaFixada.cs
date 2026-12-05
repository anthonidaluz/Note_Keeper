using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RechKeeper.Infraestrutura.Orm.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaNotaFixada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Fixada",
                table: "Notas",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fixada",
                table: "Notas");
        }
    }
}
