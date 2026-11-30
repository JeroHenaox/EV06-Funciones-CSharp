using EV06_Funciones_CSharp.Models;
namespace EV06_Funciones_CSharp.Repositories;
public interface ILibroRepository
{
    long Crear(Libro item);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(long id);
    bool Actualizar(Libro item);
    bool Eliminar(long id);
    int Contar();
}
