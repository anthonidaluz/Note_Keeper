using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Dominio.ModuloNota;

public class Nota : EntidadeBase
{
    public const int TamanhoMaximoTitulo = 100;
    public const int TamanhoMaximoDescricao = 1000;

    public const string MensagemTituloOuDescricao = "Informe um título ou uma descrição.";
    public const string MensagemForaDaColuna = "A nota não está mais nessa coluna. Atualize a página.";
    public const string MensagemOutrasCategorias =
        "Esta nota também está em outras colunas. Para deixá-la sem categoria, remova as outras categorias na edição.";

    public string Titulo { get; private set; } = string.Empty;

    public string? Descricao { get; private set; }

    public Prioridade Prioridade { get; private set; }

    public bool Arquivada { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public DateTime? DataAtualizacao { get; private set; }

    /// <summary>
    /// Ordem da nota na coluna "Sem categoria". Nasce com o instante atual (em ticks), o que a põe no fim;
    /// reordenar a coluna regrava 0..n-1, sempre menores que qualquer valor em ticks.
    /// </summary>
    public long PosicaoSemCategoria { get; private set; } = DateTime.UtcNow.Ticks;

    public List<Categoria> Categorias { get; private set; } = [];

    protected Nota() { }

    public Nota(string? titulo, string? descricao, Prioridade prioridade, IEnumerable<Categoria>? categorias = null)
    {
        DefinirDados(titulo, descricao, prioridade);
        DefinirCategorias(categorias ?? []);

        DataCriacao = DateTime.Now;
    }

    public void Atualizar(string? titulo, string? descricao, Prioridade prioridade, IEnumerable<Categoria> categorias)
    {
        DefinirDados(titulo, descricao, prioridade);
        DefinirCategorias(categorias);

        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Tira a nota da listagem padrão (RN08). Não faz nada se ela já estiver arquivada.
    /// </summary>
    public void Arquivar()
    {
        DefinirArquivamento(true);
    }

    /// <summary>
    /// Devolve a nota à listagem padrão (RN08). Não faz nada se ela já estiver ativa.
    /// </summary>
    public void Desarquivar()
    {
        DefinirArquivamento(false);
    }

    /// <summary>
    /// Move a nota de uma coluna do quadro para outra (<c>null</c> = "Sem categoria") (RN11).
    /// Troca só o vínculo com a origem pelo vínculo com o destino; as demais categorias continuam.
    /// Se a nota já estiver no destino, apenas sai da origem.
    /// </summary>
    /// <returns>Os erros que impedem a movimentação; vazia quando a nota foi movida.</returns>
    public List<string> MoverEntreCategorias(Categoria? origem, Categoria? destino)
    {
        if (origem?.Id == destino?.Id)
        {
            return [];
        }

        bool estaNaOrigem = origem is null
            ? Categorias.Count == 0
            : Categorias.Any(c => c.Id == origem.Id);

        if (!estaNaOrigem)
        {
            return [MensagemForaDaColuna];
        }

        if (destino is null)
        {
            // Só cai em "Sem categoria" quem fica sem nenhuma categoria.
            if (Categorias.Count > 1)
            {
                return [MensagemOutrasCategorias];
            }

            Categorias.Clear();
            PosicaoSemCategoria = DateTime.UtcNow.Ticks;
        }
        else
        {
            if (origem is not null)
            {
                Categorias.RemoveAll(c => c.Id == origem.Id);
            }

            if (Categorias.All(c => c.Id != destino.Id))
            {
                Categorias.Add(destino);
            }
        }

        DataAtualizacao = DateTime.Now;

        return [];
    }

    /// <summary>
    /// Define a ordem da nota na coluna "Sem categoria" (0 = topo).
    /// </summary>
    public void DefinirPosicaoSemCategoria(long posicao)
    {
        PosicaoSemCategoria = posicao;
    }

    /// <summary>
    /// Título e descrição são opcionais, mas a nota precisa de pelo menos um dos dois (RN01).
    /// </summary>
    public override List<string> Validar()
    {
        List<string> erros = [];

        if (Titulo.Length == 0 && Descricao is null)
        {
            erros.Add(MensagemTituloOuDescricao);
        }

        if (Titulo.Length > TamanhoMaximoTitulo)
        {
            erros.Add($"O título deve ter no máximo {TamanhoMaximoTitulo} caracteres.");
        }

        if (Descricao?.Length > TamanhoMaximoDescricao)
        {
            erros.Add($"A descrição deve ter no máximo {TamanhoMaximoDescricao} caracteres.");
        }

        if (!Enum.IsDefined(Prioridade))
        {
            erros.Add("A prioridade informada é inválida.");
        }

        return erros;
    }

    /// <summary>
    /// A mudança de arquivamento conta como atualização (RN09).
    /// </summary>
    private void DefinirArquivamento(bool arquivada)
    {
        if (Arquivada == arquivada)
        {
            return;
        }

        Arquivada = arquivada;
        DataAtualizacao = DateTime.Now;
    }

    private void DefinirDados(string? titulo, string? descricao, Prioridade prioridade)
    {
        Titulo = titulo?.Trim() ?? string.Empty;
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        Prioridade = prioridade;
    }

    /// <summary>
    /// Sincroniza a lista atual com a nova seleção, sem repetir categorias (RN05).
    /// Altera a lista no lugar para que o EF Core detecte só os vínculos adicionados/removidos.
    /// </summary>
    private void DefinirCategorias(IEnumerable<Categoria> categorias)
    {
        List<Categoria> novas = categorias.DistinctBy(c => c.Id).ToList();

        HashSet<Guid> idsNovos = novas.Select(c => c.Id).ToHashSet();

        Categorias.RemoveAll(c => !idsNovos.Contains(c.Id));

        HashSet<Guid> idsAtuais = Categorias.Select(c => c.Id).ToHashSet();

        Categorias.AddRange(novas.Where(c => !idsAtuais.Contains(c.Id)));
    }
}
