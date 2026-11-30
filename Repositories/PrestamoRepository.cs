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
        if (item.Estado != EstadoPrestamo.Activo || item.FechaDevolucion.HasValue) throw new ArgumentException("El préstamo nuevo debe estar activo.");
        using var c = _database.GetConnection();
        using var t = c.BeginTransaction();
        try
        {
            using var validar = c.CreateCommand(); validar.Transaction=t;
            validar.CommandText="SELECT COUNT(*) FROM usuarios WHERE id=$id AND activo=1";
            validar.Parameters.AddWithValue("$id",item.UsuarioId);
            if(Convert.ToInt32(validar.ExecuteScalar())!=1) throw new InvalidOperationException("Usuario inexistente o inactivo.");
            using var disponible=c.CreateCommand(); disponible.Transaction=t;
            disponible.CommandText="SELECT COUNT(*) FROM libros WHERE id=$id AND disponible=1"; disponible.Parameters.AddWithValue("$id",item.LibroId);
            if(Convert.ToInt32(disponible.ExecuteScalar())!=1) throw new LibroNoDisponibleException();
            using var cmd=c.CreateCommand(); cmd.Transaction=t;
            cmd.CommandText="INSERT INTO prestamos (libro_id,usuario_id,fecha_prestamo,fecha_limite,fecha_devolucion,estado) VALUES ($libro_id,$usuario_id,$fecha_prestamo,$fecha_limite,$fecha_devolucion,$estado) RETURNING id";
            Parametros(cmd,item); long id=Convert.ToInt64(cmd.ExecuteScalar());
            using var libro=c.CreateCommand(); libro.Transaction=t;
            libro.CommandText="UPDATE libros SET disponible=0 WHERE id=$id AND disponible=1";
            libro.Parameters.AddWithValue("$id",item.LibroId);
            if(libro.ExecuteNonQuery()!=1) throw new LibroNoDisponibleException();
            t.Commit(); return id;
        }
        catch { t.Rollback(); throw; }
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
        using var c=_database.GetConnection(); using var t=c.BeginTransaction();
        try
        {
            using var cmd=c.CreateCommand(); cmd.Transaction=t;
            cmd.CommandText="UPDATE prestamos SET fecha_limite=$limite, fecha_devolucion=$devolucion, estado=$estado WHERE id=$id AND libro_id=$libro AND usuario_id=$usuario AND fecha_prestamo=$inicio AND fecha_devolucion IS NULL";
            cmd.Parameters.AddWithValue("$limite",item.FechaDevolucionEsperada.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$devolucion",(object?)item.FechaDevolucion?.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$estado",item.Estado.ToString()); cmd.Parameters.AddWithValue("$id",item.Id);
            cmd.Parameters.AddWithValue("$libro",item.LibroId); cmd.Parameters.AddWithValue("$usuario",item.UsuarioId);
            cmd.Parameters.AddWithValue("$inicio",item.FechaPrestamo.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));
            if(cmd.ExecuteNonQuery()!=1) { t.Rollback(); return false; }
            if(item.Estado==EstadoPrestamo.Devuelto)
            {
                using var libro=c.CreateCommand(); libro.Transaction=t;
                libro.CommandText="UPDATE libros SET disponible=1 WHERE id=$id"; libro.Parameters.AddWithValue("$id",item.LibroId);
                if(libro.ExecuteNonQuery()!=1) throw new InvalidOperationException("Libro no encontrado.");
            }
            t.Commit(); return true;
        }
        catch { t.Rollback(); throw; }
    }
    public bool Eliminar(long id)
    {
        using var c=_database.GetConnection(); using var cmd=c.CreateCommand();
        cmd.CommandText="DELETE FROM prestamos WHERE id=$id AND estado='Devuelto'"; cmd.Parameters.AddWithValue("$id",id);
        return cmd.ExecuteNonQuery()>0;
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
