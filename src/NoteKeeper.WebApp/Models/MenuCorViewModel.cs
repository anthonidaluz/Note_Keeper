using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Models;

/// <summary>
/// Ícone de paleta de um cartão (nota ou categoria): para qual controller enviar a cor e como chamar o
/// cartão no rótulo acessível.
/// </summary>
public sealed record MenuCorViewModel(string Controlador, Guid Id, Cor Cor, string Rotulo);
