using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Infraestrutura.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.ModuloCategoria;

public class RepositorioCategoriaEmOrm(NoteKeeperDbContext contexto)
    : RepositorioBaseEmOrm<Categoria>(contexto), IRepositorioCategoria
{
    public async Task<bool> ExisteComTituloAsync(string titulo, Guid? idIgnorado = null)
    {
        string tituloNormalizado = titulo.Trim().ToUpper();

        return await registros.AnyAsync(c =>
            c.Titulo.ToUpper() == tituloNormalizado
            && (idIgnorado == null || c.Id != idIgnorado));
    }
}