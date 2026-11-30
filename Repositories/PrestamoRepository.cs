using Microsoft.Data.Sqlite;
using System.Globalization;
using EV06_Funciones_CSharp.Data;
using EV06_Funciones_CSharp.Models;
namespace EV06_Funciones_CSharp.Repositories;
public class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;
    public PrestamoRepository(Database database) => _database = database;
    public long Crear(Prestamo item)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO prestamos (libro_id,usuario_id,fecha_prestamo,fecha_limite,fecha_devolucion,estado) VALUES ($libro_id,$usuario_id,$fecha_prestamo,$fecha_limite,$fecha_devolucion,$estado) RETURNING id";
        Parametros(cmd, item);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }
    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id,libro_id,usuario_id,fecha_prestamo,fecha_limite,fecha_devolucion,estado FROM prestamos ORDER BY id";
        using var r = cmd.ExecuteReader();
        var items = new List<Prestamo>();
        while (r.Read()) items.Add(MapearPrestamo(r));
        return items;
    }
    public Prestamo? ObtenerPorId(long id)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id,libro_id,usuario_id,fecha_prestamo,fecha_limite,fecha_devolucion,estado FROM prestamos WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapearPrestamo(r) : null;
    }
    public bool Actualizar(Prestamo item)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE prestamos SET libro_id=$libro_id,usuario_id=$usuario_id,fecha_prestamo=$fecha_prestamo,fecha_limite=$fecha_limite,fecha_devolucion=$fecha_devolucion,estado=$estado WHERE id=$id";
        Parametros(cmd, item);
        cmd.Parameters.AddWithValue("$id", item.Id);
        return cmd.ExecuteNonQuery() > 0;
    }
    public bool Eliminar(long id)
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM prestamos WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
    public int Contar()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM prestamos";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
    private static void Parametros(SqliteCommand cmd, Prestamo item)
    {
        cmd.Parameters.AddWithValue("$libro_id", item.LibroId);
        cmd.Parameters.AddWithValue("$usuario_id", item.UsuarioId);
        cmd.Parameters.AddWithValue("$fecha_prestamo", item.FechaPrestamo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$fecha_limite", item.FechaDevolucionEsperada.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$fecha_devolucion", (object?)item.FechaDevolucion?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$estado", item.Estado.ToString());
    }
    private static Prestamo MapearPrestamo(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        LibroId = r.GetInt32(1),
        UsuarioId = r.GetInt32(2),
        FechaPrestamo = DateTime.ParseExact(r.GetString(3), "yyyy-MM-dd", CultureInfo.InvariantCulture),
        FechaDevolucionEsperada = DateTime.ParseExact(r.GetString(4), "yyyy-MM-dd", CultureInfo.InvariantCulture),
        FechaDevolucion = r.IsDBNull(5) ? null : DateTime.ParseExact(r.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture),
        Estado = Enum.Parse<EstadoPrestamo>(r.GetString(6)),
    };
    public int ContarActivos()
    {
        using var c = _database.GetConnection();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM prestamos WHERE fecha_devolucion IS NULL AND fecha_limite >= $hoy";
        cmd.Parameters.AddWithValue("$hoy", DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
