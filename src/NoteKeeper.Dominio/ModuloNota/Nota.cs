using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Dominio.ModuloNota;

public class Nota : EntidadeBase
{
    public const int TamanhoMaximoTitulo = 100;
    public const int TamanhoMaximoDescricao = 1000;

    public const int QuantidadeMaximaItens = 50;

    public const string MensagemTituloOuDescricao = "Informe um título, uma descrição ou um item da lista.";

    private readonly List<ItemChecklist> itens = [];

    public string Titulo { get; private set; } = string.Empty;

    public string? Descricao { get; private set; }

    public Prioridade Prioridade { get; private set; }

    public Cor Cor { get; private set; }

    /// <summary>
    /// Lista de tarefas da nota (RF16), na ordem definida por <see cref="ItemChecklist.Ordem"/>.
    /// </summary>
    public IReadOnlyCollection<ItemChecklist> Itens => itens;

    /// <summary>
    /// Categorias da nota (RN05): de nenhuma a várias, sem repetir.
    /// </summary>
    public List<Categoria> Categorias { get; private set; } = [];

    public bool Arquivada { get; private set; }

    /// <summary>
    /// Nota fixada no topo do mural (RF17). Só notas ativas ficam fixadas.
    /// </summary>
    public bool Fixada { get; private set; }

    /// <summary>
    /// Lugar da nota na ordem personalizada (RF18): menor vem antes. Notas novas nascem com 0 e, no
    /// empate, a mais recente vem primeiro, então entram no topo.
    /// </summary>
    public int Posicao { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public DateTime? DataAtualizacao { get; private set; }

    protected Nota() { }

    public Nota(
        string? titulo,
        string? descricao,
        Prioridade prioridade,
        Cor cor = Cor.Padrao,
        IEnumerable<DadosItemChecklist>? itens = null,
        IEnumerable<Categoria>? categorias = null)
    {
        DefinirDados(titulo, descricao, prioridade, cor, itens);
        DefinirCategorias(categorias ?? []);

        DataCriacao = DateTime.Now;
    }

    /// <summary>
    /// Atualiza os dados da nota. Sem <paramref name="categorias"/>, as categorias atuais continuam.
    /// </summary>
    public void Atualizar(
        string? titulo,
        string? descricao,
        Prioridade prioridade,
        Cor cor = Cor.Padrao,
        IEnumerable<DadosItemChecklist>? itens = null,
        IEnumerable<Categoria>? categorias = null)
    {
        DefinirDados(titulo, descricao, prioridade, cor, itens);

        if (categorias is not null)
        {
            DefinirCategorias(categorias);
        }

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
    /// Fixa ou desafixa a nota no topo do mural (RF17). Uma nota arquivada não pode ser fixada;
    /// não faz nada se já estiver no estado pedido. Retorna <c>false</c> se a nota estiver arquivada.
    /// </summary>
    public bool DefinirFixacao(bool fixada)
    {
        if (fixada && Arquivada)
        {
            return false;
        }

        if (Fixada != fixada)
        {
            Fixada = fixada;
            DataAtualizacao = DateTime.Now;
        }

        return true;
    }

    /// <summary>
    /// Define o lugar da nota na ordem personalizada (RF18). Não conta como atualização do conteúdo.
    /// </summary>
    public void DefinirPosicao(int posicao) => Posicao = posicao;

    /// <summary>
    /// Troca a cor do cartão (RF15). Não faz nada se a cor já for a mesma.
    /// </summary>
    public void DefinirCor(Cor cor)
    {
        if (Cor == cor)
        {
            return;
        }

        Cor = cor;
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Marca ou desmarca um item da lista (RF16). Retorna <c>false</c> se o item não for desta nota.
    /// </summary>
    public bool AlternarItem(Guid itemId)
    {
        ItemChecklist? item = itens.FirstOrDefault(i => i.Id == itemId);

        if (item is null)
        {
            return false;
        }

        item.Alternar();
        DataAtualizacao = DateTime.Now;

        return true;
    }

    /// <summary>
    /// Título, descrição e lista são opcionais, mas a nota precisa de pelo menos um dos dois (RN01).
    /// </summary>
    public override List<string> Validar()
    {
        List<string> erros = [];

        if (Titulo.Length == 0 && Descricao is null && itens.Count == 0)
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

        if (!Enum.IsDefined(Cor))
        {
            erros.Add("A cor informada é inválida.");
        }

        if (itens.Count > QuantidadeMaximaItens)
        {
            erros.Add($"A lista deve ter no máximo {QuantidadeMaximaItens} itens.");
        }

        if (itens.Any(i => i.Texto.Length > ItemChecklist.TamanhoMaximoTexto))
        {
            erros.Add($"Cada item da lista deve ter no máximo {ItemChecklist.TamanhoMaximoTexto} caracteres.");
        }

        return erros;
    }

    /// <summary>
    /// A mudança de arquivamento conta como atualização (RN09). Arquivar desafixa a nota (RF17).
    /// </summary>
    private void DefinirArquivamento(bool arquivada)
    {
        if (Arquivada == arquivada)
        {
            return;
        }

        Arquivada = arquivada;

        if (arquivada)
        {
            Fixada = false;
        }

        DataAtualizacao = DateTime.Now;
    }

    private void DefinirDados(
        string? titulo,
        string? descricao,
        Prioridade prioridade,
        Cor cor,
        IEnumerable<DadosItemChecklist>? itens)
    {
        Titulo = titulo?.Trim() ?? string.Empty;
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        Prioridade = prioridade;
        Cor = cor;
        DefinirItens(itens ?? []);
    }

    /// <summary>
    /// Substitui a lista pela informada, na mesma ordem, ignorando itens sem texto. Um item com o
    /// <see cref="DadosItemChecklist.Id"/> de um item existente é atualizado no lugar (mesmo registro).
    /// </summary>
    private void DefinirItens(IEnumerable<DadosItemChecklist> dados)
    {
        List<ItemChecklist> novaLista = [];

        foreach (DadosItemChecklist dado in dados)
        {
            if (string.IsNullOrWhiteSpace(dado.Texto))
            {
                continue;
            }

            string texto = dado.Texto.Trim();
            int ordem = novaLista.Count;

            ItemChecklist? existente = itens.FirstOrDefault(i => i.Id == dado.Id && !novaLista.Contains(i));

            if (existente is null)
            {
                novaLista.Add(new ItemChecklist(texto, dado.Concluido, ordem));
                continue;
            }

            existente.Atualizar(texto, dado.Concluido, ordem);
            novaLista.Add(existente);
        }

        itens.RemoveAll(i => !novaLista.Contains(i));
        itens.AddRange(novaLista.Where(i => !itens.Contains(i)));
    }

    /// <summary>
    /// Sincroniza a lista atual com a nova seleção, sem repetir categorias (RN05). Altera a lista no
    /// lugar, para o EF Core gravar só os vínculos adicionados e removidos.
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
