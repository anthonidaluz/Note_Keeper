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

        builder.Property(n => n.Cor)
            .HasConversion<int>()
            .IsRequired();

        // Lista de tarefas (RF16): os itens só existem dentro da nota e saem junto com ela.
        builder.OwnsMany(n => n.Itens, item =>
        {
            item.ToTable("ItensChecklist");

            item.WithOwner().HasForeignKey("NotaId");

            item.HasKey(i => i.Id);

            item.Property(i => i.Id)
                .ValueGeneratedNever();

            item.Property(i => i.Texto)
                .IsRequired()
                .HasMaxLength(ItemChecklist.TamanhoMaximoTexto);

            item.Property(i => i.Concluido)
                .IsRequired();

            item.Property(i => i.Ordem)
                .IsRequired();
        });

        builder.Navigation(n => n.Itens)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(n => n.Arquivada)
            .IsRequired();

        builder.Property(n => n.Fixada)
            .IsRequired();

        builder.Property(n => n.Posicao)
            .IsRequired();

        builder.Property(n => n.DataCriacao)
            .IsRequired();

        // Excluir uma nota ou uma categoria remove só os vínculos da junção (RN07).
        builder.HasMany(n => n.Categorias)
            .WithMany(c => c.Notas)
            .UsingEntity<Dictionary<string, object>>(
                "NotaCategoria",
                direita => direita.HasOne<Categoria>().WithMany().HasForeignKey("CategoriaId").OnDelete(DeleteBehavior.Cascade),
                esquerda => esquerda.HasOne<Nota>().WithMany().HasForeignKey("NotaId").OnDelete(DeleteBehavior.Cascade),
                juncao =>
                {
                    juncao.ToTable("NotaCategoria");
                    juncao.HasKey("NotaId", "CategoriaId");
                });
    }
}