using Microsoft.Data.Sqlite;

namespace EV06_Funciones_CSharp.Data;

public class Database
{
    public string Ruta { get; }
    private readonly string _connectionString;

    public Database(string? ruta = null)
    {
        var carpeta = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "BibliotecaADSO");

        Ruta = ruta ?? Path.Combine(carpeta, "biblioteca.db");

        Directory.CreateDirectory(
            Path.GetDirectoryName(Path.GetFullPath(Ruta))!);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Ruta,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        }.ToString();
    }

    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);

        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void Initialize()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS libros (
                id INTEGER PRIMARY KEY,
                isbn TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK(length(trim(isbn))>0),
                titulo TEXT NOT NULL CHECK(length(trim(titulo))>0),
                autor TEXT NOT NULL CHECK(length(trim(autor))>0),
                anio INTEGER NOT NULL CHECK(anio>0),
                categoria TEXT NOT NULL,
                disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0,1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY,
                documento TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK(length(trim(documento))>0),
                nombre TEXT NOT NULL CHECK(length(trim(nombre))>0),
                contacto TEXT NOT NULL,
                activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0,1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS prestamos (
                id INTEGER PRIMARY KEY,
                libro_id INTEGER NOT NULL REFERENCES libros(id),
                usuario_id INTEGER NOT NULL REFERENCES usuarios(id),
                fecha_prestamo TEXT NOT NULL,
                fecha_limite TEXT NOT NULL CHECK(fecha_limite>=fecha_prestamo),
                fecha_devolucion TEXT,
                estado TEXT NOT NULL CHECK(estado IN ('Activo','Devuelto','Vencido')),
                CHECK((estado='Devuelto' AND fecha_devolucion IS NOT NULL
                AND fecha_devolucion>=fecha_prestamo)
                OR (estado<>'Devuelto' AND fecha_devolucion IS NULL))
            ) STRICT;

            CREATE UNIQUE INDEX IF NOT EXISTS prestamo_abierto
            ON prestamos(libro_id) WHERE fecha_devolucion IS NULL;
            """;

        command.ExecuteNonQuery();
    }
}