using Microsoft.Data.Sqlite;
using System.Globalization;
using EV06_Funciones_CSharp.Data;
using EV06_Funciones_CSharp.Models;
namespace EV06_Funciones_CSharp.Repositories;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;
    public UsuarioRepository(Database database) => _database = database;
    public long Crear(Usuario item)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO usuarios (documento,nombre,contacto,activo) VALUES ($documento,$nombre,$contacto,$activo) RETURNING id";
        Parametros(cmd, item);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }
    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id,documento,nombre,contacto,activo FROM usuarios ORDER BY id";
        using var r = cmd.ExecuteReader();
        var items = new List<Usuario>();
        while (r.Read()) items.Add(MapearUsuario(r));
        return items;
    }
    public Usuario? ObtenerPorId(long id)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id,documento,nombre,contacto,activo FROM usuarios WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapearUsuario(r) : null;
    }
    public bool Actualizar(Usuario item)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE usuarios SET documento=$documento,nombre=$nombre,contacto=$contacto,activo=$activo WHERE id=$id";
        Parametros(cmd, item);
        cmd.Parameters.AddWithValue("$id", item.Id);
        return cmd.ExecuteNonQuery() > 0;
    }
    public bool Eliminar(long id)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM usuarios WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
    public int Contar()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM usuarios";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
    private static void Parametros(SqliteCommand cmd, Usuario item)
    {
        cmd.Parameters.AddWithValue("$documento", item.Documento);
        cmd.Parameters.AddWithValue("$nombre", item.Nombre);
        cmd.Parameters.AddWithValue("$contacto", item.Contacto);
        cmd.Parameters.AddWithValue("$activo", item.Activo ? 1 : 0);
    }
    private static Usuario MapearUsuario(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Documento = r.GetString(1),
        Nombre = r.GetString(2),
        Contacto = r.GetString(3),
        Activo = r.GetInt32(4) == 1,
    };
}
