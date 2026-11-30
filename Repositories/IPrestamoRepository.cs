using EV06_Funciones_CSharp.Models;
namespace EV06_Funciones_CSharp.Repositories;
public interface IPrestamoRepository
{
    long Crear(Prestamo item);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo item);
    bool Eliminar(long id);
    int Contar();
    int ContarActivos();
}
