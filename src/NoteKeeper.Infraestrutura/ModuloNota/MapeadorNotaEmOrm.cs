using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Infraestrutura.ModuloNota;

public class MapeadorNotaEmOrm : IEntityTypeConfiguration<Nota>
{
    public void Configure(EntityTypeBuilder<Nota> builder)
    {
        builder.ToTable("Notas");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .ValueGeneratedNever();

        // Título opcional (RN01): vazio quando a nota tem só descrição.
        builder.Property(n => n.Titulo)
            .IsRequired()
            .HasMaxLength(Nota.TamanhoMaximoTitulo);

        builder.Property(n => n.Descricao)
            .HasMaxLength(Nota.TamanhoMaximoDescricao);

        builder.Property(n => n.Prioridade)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(n => n.Arquivada)
            .IsRequired();

        builder.Property(n => n.DataCriacao)
            .IsRequired();
    }
}