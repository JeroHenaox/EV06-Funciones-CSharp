using EV06_Funciones_CSharp.Models;
namespace EV06_Funciones_CSharp.Repositories;
public interface IUsuarioRepository
{
    long Crear(Usuario item);
    IReadOnlyList<Usuario> ObtenerTodos();
    Usuario? ObtenerPorId(long id);
    bool Actualizar(Usuario item);
    bool Eliminar(long id);
    int Contar();
}
