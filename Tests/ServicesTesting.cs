using EV06_Funciones_CSharp.Data;
using EV06_Funciones_CSharp.Models;
using EV06_Funciones_CSharp.Repositories;
using EV06_Funciones_CSharp.Services;
using Microsoft.Data.Sqlite;

namespace EV06_Funciones_CSharp.Tests;

public static class ServicesTesting
{
    public static void Ejecutar()
    {
        string ruta = Path.Combine(
            Path.GetTempPath(),
            $"biblioteca-test-{Guid.NewGuid()}.db");

        int correctas = 0;
        int fallidas = 0;

        void Verificar(string nombre, bool resultado)
        {
            if (resultado)
            {
                correctas++;
                Console.WriteLine($"[PASS] {nombre}");
            }
            else
            {
                fallidas++;
                Console.WriteLine($"[FAIL] {nombre}");
            }
        }

        try
        {
            var db = new Database(ruta);
            db.Initialize();

            var libros = new LibroService(new LibroRepository(db));
            var usuarios = new UsuarioService(new UsuarioRepository(db));
            var prestamos = new PrestamoService(new PrestamoRepository(db));

            Console.WriteLine("===== PRUEBAS DE SERVICIOS =====");

            var libro1 = new Libro
            {
                Titulo = "Zorro",
                Autor = "Autor uno",
                ISBN = "9781234567890",
                Anio = 2020,
                Categoria = "Novela",
                Disponible = true
            };

            var libro2 = new Libro
            {
                Titulo = "Aventura",
                Autor = "Autor dos",
                ISBN = "9781234567891",
                Anio = 2022,
                Categoria = "Ficcion",
                Disponible = true
            };

            libros.AgregarLibro(libro1);
            libros.AgregarLibro(libro2);

            Verificar("Registro de libros",
                libros.TotalLibros() == 2);

            Verificar("Busqueda por ISBN",
                libros.BuscarPorISBN(libro1.ISBN)?.Id == libro1.Id);

            Verificar("Busqueda por titulo",
                libros.BuscarPorTitulo("zorro").Count == 1);

            Verificar("Busqueda por autor",
                libros.BuscarPorAutor("Autor uno").Count == 1);

            Verificar("Ordenamiento de libros",
                libros.OrdenarPorTitulo().First().Titulo == "Aventura");

            var usuario1 = new Usuario
            {
                Nombre = "Juan Perez",
                Documento = "10001",
                Contacto = "3001234567",
                Activo = true
            };

            var usuario2 = new Usuario
            {
                Nombre = "Ana Lopez",
                Documento = "10002",
                Contacto = "3009876543",
                Activo = true
            };

            usuarios.AgregarUsuario(usuario1);
            usuarios.AgregarUsuario(usuario2);

            Verificar("Registro de usuarios",
                usuarios.TotalUsuarios() == 2);

            Verificar("Busqueda por documento",
                usuarios.BuscarPorDocumento("10001")?.Id == usuario1.Id);

            Verificar("Busqueda por nombre",
                usuarios.BuscarPorNombre("Juan").Count == 1);

            Verificar("Ordenamiento de usuarios",
                usuarios.OrdenarPorNombre().First().Nombre == "Ana Lopez");

            Verificar("Usuarios activos",
                usuarios.TotalActivos() == 2);

            var prestamo = new Prestamo(
                0,
                usuario1.Id,
                libro1.Id,
                DateTime.Today,
                DateTime.Today.AddDays(7));

            prestamos.AgregarPrestamo(prestamo);

            Verificar("Registro de prestamo",
                prestamos.TotalPrestamos() == 1);

            Verificar("Busqueda de prestamo",
                prestamos.BuscarPorId(prestamo.Id) != null);

            Verificar("Libro no disponible durante prestamo",
                libros.ObtenerPorId(libro1.Id)?.Disponible == false);

            Verificar("KPI de prestamos activos",
                prestamos.TotalActivos() == 1);

            Verificar("KPI de libros prestados",
                libros.TotalPrestados() == 1);

            prestamo.FechaDevolucion = DateTime.Today;
            prestamo.Estado = EstadoPrestamo.Devuelto;

            Verificar("Registro de devolucion",
                prestamos.Actualizar(prestamo));

            Verificar("Libro disponible despues de devolucion",
                libros.ObtenerPorId(libro1.Id)?.Disponible == true);

            Verificar("KPI de prestamos devueltos",
                prestamos.TotalDevueltos() == 1);

            Verificar("Promedio de dias de prestamo",
                prestamos.PromedioDiasPrestamo() == 0);

            bool libroInvalido = false;

            try
            {
                libros.AgregarLibro(new Libro
                {
                    Titulo = "",
                    Autor = "Prueba",
                    ISBN = "123",
                    Anio = 2020
                });
            }
            catch (ArgumentException)
            {
                libroInvalido = true;
            }

            Verificar("Validacion de libro invalido", libroInvalido);

            bool isbnDuplicado = false;

            try
            {
                libros.AgregarLibro(new Libro
                {
                    Titulo = "Duplicado",
                    Autor = "Prueba",
                    ISBN = libro1.ISBN,
                    Anio = 2020,
                    Categoria = "Prueba"
                });
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                isbnDuplicado = true;
            }

            Verificar("Validacion de ISBN duplicado", isbnDuplicado);

            var dbNueva = new Database(ruta);
            dbNueva.Initialize();

            var librosPersistidos =
                new LibroService(new LibroRepository(dbNueva));

            Verificar("Persistencia de datos",
                librosPersistidos.TotalLibros() == 2);

            Verificar("Eliminacion de prestamo",
                prestamos.EliminarPrestamo(prestamo.Id));

            Verificar("Eliminacion de libro",
                libros.EliminarLibro(libro2.Id));

            Verificar("Eliminacion de usuario",
                usuarios.EliminarUsuario(usuario2.Id));
        }
        catch (Exception ex)
        {
            fallidas++;
            Console.WriteLine($"[ERROR] {ex.Message}");
        }
        finally
        {
            SqliteConnection.ClearAllPools();

            if (File.Exists(ruta))
                File.Delete(ruta);
        }

        Console.WriteLine("\n===== RESULTADOS =====");
        Console.WriteLine($"Correctas: {correctas}");
        Console.WriteLine($"Fallidas: {fallidas}");

        Environment.ExitCode = fallidas == 0 ? 0 : 1;
    }
}