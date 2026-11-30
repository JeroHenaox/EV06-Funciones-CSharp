namespace EV06_Funciones_CSharp.Models;
public class LibroNoDisponibleException : InvalidOperationException
{
    public LibroNoDisponibleException() : base("El libro no está disponible para préstamo.") { }
}
