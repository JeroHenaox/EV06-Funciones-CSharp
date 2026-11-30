using Microsoft.Data.Sqlite;
namespace EV06_Funciones_CSharp.Data;
public class Database
{
    public string Ruta { get; }
    private readonly string _connectionString;
    public Database()
    {
        var carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BibliotecaADSO");
        Directory.CreateDirectory(carpeta);
        Ruta = Path.Combine(carpeta, "biblioteca.db");
        _connectionString = new SqliteConnectionStringBuilder { DataSource = Ruta, Mode = SqliteOpenMode.ReadWriteCreate, ForeignKeys = true }.ToString();
    }
    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }
}
