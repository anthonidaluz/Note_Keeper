using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Dominio.ModuloCategoria;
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

        builder.Property(n => n.PosicaoSemCategoria)
            .IsRequired();

        // Junção explícita com a posição da nota em cada coluna (RN11).
        // Excluir uma nota ou uma categoria remove só os vínculos da junção (RN07).
        builder.HasMany(n => n.Categorias)
            .WithMany(c => c.Notas)
            .UsingEntity<NotaCategoria>(
                direita => direita.HasOne<Categoria>().WithMany().HasForeignKey(v => v.CategoriaId).OnDelete(DeleteBehavior.Cascade),
                esquerda => esquerda.HasOne<Nota>().WithMany().HasForeignKey(v => v.NotaId).OnDelete(DeleteBehavior.Cascade),
                juncao =>
                {
                    juncao.ToTable("NotaCategoria");
                    juncao.HasKey(v => new { v.NotaId, v.CategoriaId });
                    juncao.Property(v => v.Posicao).IsRequired();
                });
    }
}
