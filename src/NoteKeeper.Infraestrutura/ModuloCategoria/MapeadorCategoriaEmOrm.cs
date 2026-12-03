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

        builder.Property(c => c.Titulo)
            .IsRequired()
            .HasMaxLength(Categoria.TamanhoMaximoTitulo);

        builder.Property(c => c.Cor)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.Posicao)
            .IsRequired();

        builder.Property(c => c.DataCriacao)
            .IsRequired();

        builder.HasIndex(c => c.Titulo);
    }
}
