using Microsoft.Data.Sqlite;
using System.Globalization;
using EV06_Funciones_CSharp.Data;
using EV06_Funciones_CSharp.Models;
namespace EV06_Funciones_CSharp.Repositories;
public class LibroRepository : ILibroRepository
{
    private readonly Database _database;
    public LibroRepository(Database database) => _database = database;
    public long Crear(Libro item)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO libros (isbn,titulo,autor,anio,categoria,disponible) VALUES ($isbn,$titulo,$autor,$anio,$categoria,$disponible) RETURNING id";
        Parametros(cmd, item);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }
    public IReadOnlyList<Libro> ObtenerTodos()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros ORDER BY id";
        using var r = cmd.ExecuteReader();
        var items = new List<Libro>();
        while (r.Read()) items.Add(MapearLibro(r));
        return items;
    }
    public Libro? ObtenerPorId(long id)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapearLibro(r) : null;
    }
    public bool Actualizar(Libro item)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE libros SET isbn=$isbn,titulo=$titulo,autor=$autor,anio=$anio,categoria=$categoria,disponible=$disponible WHERE id=$id";
        Parametros(cmd, item);
        cmd.Parameters.AddWithValue("$id", item.Id);
        return cmd.ExecuteNonQuery() > 0;
    }
    public bool Eliminar(long id)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM libros WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
    public int Contar()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM libros";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
    private static void Parametros(SqliteCommand cmd, Libro item)
    {
        cmd.Parameters.AddWithValue("$isbn", item.ISBN);
        cmd.Parameters.AddWithValue("$titulo", item.Titulo);
        cmd.Parameters.AddWithValue("$autor", item.Autor);
        cmd.Parameters.AddWithValue("$anio", item.Anio);
        cmd.Parameters.AddWithValue("$categoria", item.Categoria);
        cmd.Parameters.AddWithValue("$disponible", item.Disponible ? 1 : 0);
    }
    private static Libro MapearLibro(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        ISBN = r.GetString(1),
        Titulo = r.GetString(2),
        Autor = r.GetString(3),
        Anio = r.GetInt32(4),
        Categoria = r.GetString(5),
        Disponible = r.GetInt32(6) == 1,
    };
}
