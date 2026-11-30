using EV06_Funciones_CSharp.Data;
using EV06_Funciones_CSharp.Models;
using EV06_Funciones_CSharp.Repositories;
using EV06_Funciones_CSharp.Services;
using EV06_Funciones_CSharp.Tests;
using Microsoft.Data.Sqlite;
using System.Globalization;

if (args.Contains("--test-services"))
{
    ServicesTesting.Ejecutar();
    return;
}

Database database;
try { database = new Database(); database.Initialize(); }
catch (Exception ex) { Console.WriteLine("No se pudo iniciar la base de datos: " + ex.Message); return; }
var libros = new LibroService(new LibroRepository(database));
var usuarios = new UsuarioService(new UsuarioRepository(database));
var prestamos = new PrestamoService(new PrestamoRepository(database));
Console.WriteLine("==================================");
Console.WriteLine(" SISTEMA DE GESTIÓN DE BIBLIOTECA");
Console.WriteLine("==================================");



try { ShowMainMenu(); } catch (EndOfStreamException) { Console.WriteLine("Entrada finalizada."); }

void ShowMainMenu()
{
    int opcion = 0;

    while (opcion != 6)
    {
        Console.WriteLine("\n===== MENÚ PRINCIPAL =====");
        Console.WriteLine("1. Libros");
        Console.WriteLine("2. Usuarios");
        Console.WriteLine("3. Préstamos");
        Console.WriteLine("4. Búsquedas y reportes");
        Console.WriteLine("5. Guardar/Cargar datos");
        Console.WriteLine("6. Salir");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(1, 6);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => ShowBooksMenu());
                break;
            case 2:
                Ejecutar(() => ShowUsersMenu());
                break;
            case 3:
                Ejecutar(() => ShowLoansMenu());
                break;
            case 4:
                Ejecutar(() => ShowSearchReportsMenu());
                break;
            case 5:
                Ejecutar(() => ShowPersistenceMenu());
                break;
            case 6:
                Ejecutar(() => ExitSystem());
                break;
        }
    }
}

void ExitSystem()
{
    Console.WriteLine("Datos guardados automáticamente. Hasta pronto.");
}

void ShowBooksMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== MENÚ DE LIBROS =====");
        Console.WriteLine("1. Registrar libro");
        Console.WriteLine("2. Listar libros");
        Console.WriteLine("3. Consultar libro por ID o ISBN");
        Console.WriteLine("4. Actualizar libro");
        Console.WriteLine("5. Eliminar libro");
        Console.WriteLine("0. Volver al menú principal");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 5);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => RegisterBook());
                break;
            case 2:
                Ejecutar(() => ListBooksMenu());
                break;
            case 3:
                Ejecutar(() => ViewBookDetail());
                break;
            case 4:
                Ejecutar(() => UpdateBook());
                break;
            case 5:
                Ejecutar(() => DeleteBook());
                break;
            case 0:
                Console.WriteLine("Volviendo al menú principal...");
                break;
        }
    }
}

void ListBooksMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== LISTAR LIBROS =====");
        Console.WriteLine("1. Listar todos");
        Console.WriteLine("2. Listar disponibles");
        Console.WriteLine("3. Listar prestados");
        Console.WriteLine("0. Volver");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 3);

        switch (opcion)
        {
            case 1:
                Mostrar(libros.OrdenarPorTitulo());
                Pause();
                break;
            case 2:
                Mostrar(libros.OrdenarPorTitulo().Where(x=>x.Disponible));
                Pause();
                break;
            case 3:
                Mostrar(libros.OrdenarPorTitulo().Where(x=>!x.Disponible));
                Pause();
                break;
            case 0:
                Console.WriteLine("Volviendo al menú de libros...");
                break;
        }
    }
}

void RegisterBook()
{
    var item = new Libro { Titulo = Pedir("Título"), Autor = Pedir("Autor"), ISBN = Pedir("ISBN"), Anio = PedirNumero("Año"), Categoria = Pedir("Categoría") };
    libros.AgregarLibro(item); Console.WriteLine($"Libro registrado. ID: {item.Id}"); Pause();
}

void ViewBookDetail()
{
    Console.WriteLine(BuscarLibro(Pedir("ID o ISBN")).DetalleCompleto()); Pause();
}

void UpdateBook()
{
    var item = BuscarLibro(Pedir("ID o ISBN"));
    Console.WriteLine("1. Título  2. Autor  3. Año  4. Categoría  5. ISBN");
    switch (ReadOption(1,5)) { case 1: item.Titulo=Pedir("Título"); break; case 2: item.Autor=Pedir("Autor"); break; case 3: item.Anio=PedirNumero("Año"); break; case 4: item.Categoria=Pedir("Categoría"); break; case 5: item.ISBN=Pedir("ISBN"); break; }
    Console.WriteLine(libros.Actualizar(item) ? "Libro actualizado." : "No encontrado."); Pause();
}

void DeleteBook()
{
    var item = BuscarLibro(Pedir("ID o ISBN")); if (Confirmar()) Console.WriteLine(libros.EliminarLibro(item.Id) ? "Eliminado." : "No encontrado."); Pause();
}

void ShowUsersMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== MENÚ DE USUARIOS =====");
        Console.WriteLine("1. Registrar usuario");
        Console.WriteLine("2. Listar usuarios");
        Console.WriteLine("3. Consultar usuario por ID o documento");
        Console.WriteLine("4. Actualizar usuario");
        Console.WriteLine("5. Activar usuario");
        Console.WriteLine("6. Desactivar usuario");
        Console.WriteLine("7. Eliminar usuario");
        Console.WriteLine("0. Volver al menú principal");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 7);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => RegisterUser());
                break;
            case 2:
                Mostrar(usuarios.OrdenarPorNombre());
                Pause();
                break;
            case 3:
                Ejecutar(() => ViewUserDetail());
                break;
            case 4:
                Ejecutar(() => UpdateUser());
                break;
            case 5:
                Ejecutar(() => ChangeUserStatus("activar"));
                break;
            case 6:
                Ejecutar(() => ChangeUserStatus("desactivar"));
                break;
            case 7:
                Ejecutar(() => DeleteUser());
                break;
            case 0:
                Console.WriteLine("Volviendo al menú principal...");
                break;
        }
    }
}

void RegisterUser()
{
    var item = new Usuario { Nombre=Pedir("Nombre"), Documento=Pedir("Documento"), Contacto=Pedir("Contacto") }; usuarios.AgregarUsuario(item); Console.WriteLine($"Usuario registrado. ID: {item.Id}"); Pause();
}

void ViewUserDetail()
{
    Console.WriteLine(BuscarUsuario(Pedir("ID o documento")).DetalleCompleto()); Pause();
}

void UpdateUser()
{
    var item = BuscarUsuario(Pedir("ID o documento")); Console.WriteLine("1. Nombre  2. Contacto  3. Documento");
    switch(ReadOption(1,3)) { case 1: item.Nombre=Pedir("Nombre"); break; case 2: item.Contacto=Pedir("Contacto"); break; case 3: item.Documento=Pedir("Documento"); break; }
    Console.WriteLine(usuarios.Actualizar(item) ? "Usuario actualizado." : "No encontrado."); Pause();
}

void ChangeUserStatus(string accion)
{
    var item = BuscarUsuario(Pedir("ID o documento")); item.Activo = accion == "activar"; usuarios.Actualizar(item); Console.WriteLine("Estado actualizado."); Pause();
}

void DeleteUser()
{
    var item = BuscarUsuario(Pedir("ID o documento")); if (Confirmar()) Console.WriteLine(usuarios.EliminarUsuario(item.Id) ? "Eliminado." : "No encontrado."); Pause();
}

void ShowLoansMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== MENÚ DE PRÉSTAMOS =====");
        Console.WriteLine("1. Crear préstamo");
        Console.WriteLine("2. Listar préstamos");
        Console.WriteLine("3. Consultar préstamo por ID");
        Console.WriteLine("4. Registrar devolución");
        Console.WriteLine("5. Eliminar préstamo");
        Console.WriteLine("0. Volver al menú principal");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 5);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => CreateLoan());
                break;
            case 2:
                Ejecutar(() => ListLoansMenu());
                break;
            case 3:
                Ejecutar(() => ViewLoanDetail());
                break;
            case 4:
                Ejecutar(() => RegisterLoanReturn());
                break;
            case 5:
                Ejecutar(() => DeleteLoan());
                break;
            case 0:
                Console.WriteLine("Volviendo al menú principal...");
                break;
        }
    }
}

void ListLoansMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== LISTAR PRÉSTAMOS =====");
        Console.WriteLine("1. Listar todos");
        Console.WriteLine("2. Listar activos");
        Console.WriteLine("3. Listar cerrados");
        Console.WriteLine("0. Volver");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 3);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => ListAllLoans());
                break;
            case 2:
                Ejecutar(() => ListActiveLoans());
                break;
            case 3:
                Ejecutar(() => ListClosedLoans());
                break;
            case 0:
                Console.WriteLine("Volviendo al menú de préstamos...");
                break;
        }
    }
}

void CreateLoan()
{
    var usuario = BuscarUsuario(Pedir("ID o documento del usuario")); var libro = BuscarLibro(Pedir("ID o ISBN del libro"));
    if (!usuario.Activo) throw new InvalidOperationException("Usuario inactivo.");
    if (!libro.Disponible) throw new LibroNoDisponibleException();
    if (!DateTime.TryParseExact(Pedir("Fecha límite (dd/MM/yyyy)"), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)) throw new ArgumentException("Fecha inválida.");
    var item = new Prestamo(0, usuario.Id, libro.Id, DateTime.Today, fecha); prestamos.AgregarPrestamo(item); Console.WriteLine($"Préstamo registrado. ID: {item.Id}"); Pause();
}

void ViewLoanDetail()
{
    Console.WriteLine(BuscarPrestamo().DetalleCompleto()); Pause();
}

void RegisterLoanReturn()
{
    var item = BuscarPrestamo(); if (item.FechaDevolucion.HasValue) throw new InvalidOperationException("Ya devuelto."); item.FechaDevolucion=DateTime.Today; item.Estado=EstadoPrestamo.Devuelto; if (!prestamos.Actualizar(item)) throw new InvalidOperationException("No se pudo registrar la devolución."); Console.WriteLine("Devolución registrada."); Pause();
}

void DeleteLoan()
{
    var item = BuscarPrestamo(); if (!item.FechaDevolucion.HasValue) throw new InvalidOperationException("Primero registre la devolución."); if (Confirmar()) Console.WriteLine(prestamos.EliminarPrestamo(item.Id) ? "Eliminado." : "No encontrado."); Pause();
}

void ListAllLoans()
{
    Mostrar(prestamos.OrdenarPorFechaLimite()); Pause();
}

void ListActiveLoans()
{
    Mostrar(prestamos.BuscarPorEstado(EstadoPrestamo.Activo)); Pause();
}

void ListClosedLoans()
{
    Mostrar(prestamos.BuscarPorEstado(EstadoPrestamo.Devuelto)); Pause();
}

void ShowSearchReportsMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== BÚSQUEDAS Y REPORTES =====");
        Console.WriteLine("1. Buscar libro");
        Console.WriteLine("2. Buscar usuario");
        Console.WriteLine("3. Reporte de préstamos por usuario");
        Console.WriteLine("4. Reporte de préstamos por libro");
        Console.WriteLine("5. Reporte de préstamos vencidos");
        Console.WriteLine("6. Reporte general");
        Console.WriteLine("0. Volver al menú principal");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 6);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => SearchBook());
                break;
            case 2:
                Ejecutar(() => SearchUser());
                break;
            case 3:
                Ejecutar(() => ReportLoansByUser());
                break;
            case 4:
                Ejecutar(() => ReportLoansByBook());
                break;
            case 5:
                Ejecutar(() => ReportOverdueLoans());
                break;
            case 6:
                Ejecutar(() => ShowGeneralReport());
                break;
            case 0:
                Console.WriteLine("Volviendo al menú principal...");
                break;
        }
    }
}

void SearchBook()
{
    Console.WriteLine("1. Título  2. Autor  3. ID o ISBN  4. Categoría"); int opcion=ReadOption(1,4); string texto=Pedir("Búsqueda");
    switch(opcion) { case 1: Mostrar(libros.BuscarPorTitulo(texto)); break; case 2: Mostrar(libros.BuscarPorAutor(texto)); break; case 3: Console.WriteLine(BuscarLibro(texto).DetalleCompleto()); break; case 4: Mostrar(libros.ObtenerTodos().Where(x=>x.Categoria.Contains(texto,StringComparison.OrdinalIgnoreCase))); break; } Pause();
}

void SearchUser()
{
    Console.WriteLine("1. Nombre  2. ID o documento"); if(ReadOption(1,2)==1) Mostrar(usuarios.BuscarPorNombre(Pedir("Nombre"))); else Console.WriteLine(BuscarUsuario(Pedir("ID o documento")).DetalleCompleto()); Pause();
}

void ReportLoansByUser()
{
    var item=BuscarUsuario(Pedir("ID o documento")); Mostrar(prestamos.ObtenerTodos().Where(x=>x.UsuarioId==item.Id)); Pause();
}

void ReportLoansByBook()
{
    var item=BuscarLibro(Pedir("ID o ISBN")); Mostrar(prestamos.ObtenerTodos().Where(x=>x.LibroId==item.Id)); Pause();
}

void ReportOverdueLoans()
{
    Mostrar(prestamos.BuscarPorEstado(EstadoPrestamo.Vencido)); Pause();
}

void ShowGeneralReport()
{
    Console.WriteLine($"Libros: {libros.TotalLibros()} | Disponibles: {libros.TotalDisponibles()} | Prestados: {libros.TotalPrestados()}");
    Console.WriteLine($"Usuarios: {usuarios.TotalUsuarios()} | Activos: {usuarios.TotalActivos()} | Inactivos: {usuarios.TotalInactivos()}");
    Console.WriteLine($"Préstamos: {prestamos.TotalPrestamos()} | Activos: {prestamos.TotalActivos()} | Vencidos: {prestamos.TotalVencidos()} | Devueltos: {prestamos.TotalDevueltos()} | Promedio días: {prestamos.PromedioDiasPrestamo():F2}"); Pause();
}

void ShowPersistenceMenu()
{
    int opcion = -1;

    while (opcion != 0)
    {
        Console.WriteLine("\n===== GUARDAR / CARGAR DATOS =====");
        Console.WriteLine("1. Guardar datos");
        Console.WriteLine("2. Cargar datos");
        Console.WriteLine("3. Restablecer datos");
        Console.WriteLine("0. Volver al menú principal");
        Console.Write("Seleccione una opción: ");

        opcion = ReadOption(0, 3);

        switch (opcion)
        {
            case 1:
                Ejecutar(() => SaveData());
                break;
            case 2:
                Ejecutar(() => LoadData());
                break;
            case 3:
                Ejecutar(() => ResetData());
                break;
            case 0:
                Console.WriteLine("Volviendo al menú principal...");
                break;
        }
    }
}

void SaveData()
{
    Console.WriteLine("Los cambios se guardan automáticamente en " + database.Ruta); Pause();
}

void LoadData()
{
    Mostrar(libros.ObtenerTodos()); Mostrar(usuarios.ObtenerTodos()); Mostrar(prestamos.ObtenerTodos()); Pause();
}

void ResetData()
{
    if (!Confirmar()) return;
    using var c=database.GetConnection(); using var t=c.BeginTransaction();
    try { using var cmd=c.CreateCommand(); cmd.Transaction=t; cmd.CommandText="DELETE FROM prestamos; DELETE FROM libros; DELETE FROM usuarios;"; cmd.ExecuteNonQuery(); t.Commit(); Console.WriteLine("Datos restablecidos."); }
    catch { t.Rollback(); throw; } Pause();
}

int ReadOption(int minimum, int maximum)
{
    while (true)
    {
        string entrada = Console.ReadLine() ?? throw new EndOfStreamException("Entrada finalizada.");

        if (int.TryParse(entrada, out int opcion) &&
            opcion >= minimum &&
            opcion <= maximum)
        {
            return opcion;
        }

        Console.Write($"Opción inválida. Ingrese un número entre {minimum} y {maximum}: ");
    }
}

string ReadRequiredText()
{
    while (true)
    {
        string texto = Console.ReadLine() ?? throw new EndOfStreamException("Entrada finalizada.");

        if (!string.IsNullOrWhiteSpace(texto))
        {
            return texto.Trim();
        }

        Console.Write("El campo no puede quedar vacío. Intente nuevamente: ");
    }
}

void Pause()
{
    Console.WriteLine("\nPresione Enter para continuar...");
    Console.ReadLine();
}


string Pedir(string etiqueta) { Console.Write(etiqueta + ": "); return ReadRequiredText(); }
int PedirNumero(string etiqueta) { Console.Write(etiqueta + ": "); return ReadOption(1,int.MaxValue); }
bool Confirmar() { Console.Write("¿Confirma la operación? (S/N): "); return string.Equals(Console.ReadLine(),"S",StringComparison.OrdinalIgnoreCase); }
Libro BuscarLibro(string texto) => (int.TryParse(texto,out int id) ? libros.ObtenerPorId(id) : null) ?? libros.BuscarPorISBN(texto) ?? throw new InvalidOperationException("Libro no encontrado.");
Usuario BuscarUsuario(string texto) => (int.TryParse(texto,out int id) ? usuarios.ObtenerPorId(id) : null) ?? usuarios.BuscarPorDocumento(texto) ?? throw new InvalidOperationException("Usuario no encontrado.");
Prestamo BuscarPrestamo() => prestamos.BuscarPorId(PedirNumero("ID del préstamo")) ?? throw new InvalidOperationException("Préstamo no encontrado.");
void Mostrar<T>(IEnumerable<T> items) { bool alguno=false; foreach(var item in items) { alguno=true; Console.WriteLine(item switch { Libro l=>l.DetalleCompleto(), Usuario u=>u.DetalleCompleto(), Prestamo p=>p.DetalleCompleto(), _=>item is null ? "" : item.ToString() }); Console.WriteLine(); } if(!alguno) Console.WriteLine("No hay registros."); }
void Ejecutar(Action accion) { try { accion(); } catch(SqliteException ex) when(ex.SqliteErrorCode==19) { Console.WriteLine(ex.SqliteExtendedErrorCode==2067 ? "ISBN, documento o préstamo duplicado." : "Operación no permitida: restricción de datos o registros relacionados."); Pause(); } catch(EndOfStreamException) { throw; } catch(Exception ex) { Console.WriteLine("Error: " + ex.Message); Pause(); } }
