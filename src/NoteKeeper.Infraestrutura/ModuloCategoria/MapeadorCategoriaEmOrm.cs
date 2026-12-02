using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Infraestrutura.ModuloCategoria;

public class MapeadorCategoriaEmOrm : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        // Título opcional (RN03): vazio é uma categoria "Sem nome".
        builder.Property(c => c.Titulo)
            .IsRequired()
            .HasMaxLength(Categoria.TamanhoMaximoTitulo);

        builder.Property(c => c.Posicao)
            .IsRequired();

        builder.Ignore(c => c.PossuiTitulo);

        // Único só entre as categorias com título: várias podem ficar sem nome (RN04).
        // A collation padrão do SQL Server (CI) torna o índice insensível a maiúsculas/minúsculas.
        builder.HasIndex(c => c.Titulo)
            .IsUnique()
            .HasFilter("[Titulo] <> ''");
    }
}
