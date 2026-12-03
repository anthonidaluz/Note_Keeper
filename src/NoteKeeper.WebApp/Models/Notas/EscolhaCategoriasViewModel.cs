using NoteKeeper.Aplicacao.ModuloCategoria;

namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Escolha das categorias da nota (RN05): todas as que existem, com as da nota marcadas.
/// </summary>
public sealed record EscolhaCategoriasViewModel(
    IReadOnlyList<CategoriaDto> Disponiveis,
    IReadOnlyCollection<Guid> Selecionadas,
    string PrefixoId);
