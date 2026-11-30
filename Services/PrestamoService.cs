
using EV06_Funciones_CSharp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using EV06_Funciones_CSharp.Models;

namespace EV06_Funciones_CSharp.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository _repositorio;
        public PrestamoService(IPrestamoRepository repositorio) => _repositorio = repositorio;
        private IReadOnlyList<Prestamo> prestamos => _repositorio.ObtenerTodos();

        // Agregar préstamo
        public void AgregarPrestamo(Prestamo prestamo)
        {
            if (prestamo.LibroId <= 0 || prestamo.UsuarioId <= 0 || prestamo.FechaDevolucionEsperada.Date < prestamo.FechaPrestamo.Date) throw new ArgumentException("Datos del préstamo inválidos.");
            prestamo.Id = checked((int)_repositorio.Crear(prestamo));
        }

        // Eliminar préstamo por ID
        public bool EliminarPrestamo(int id)
        {
            Prestamo? prestamo = BuscarPorId(id);

            if (prestamo == null)
            {
                return false;
            }

            return _repositorio.Eliminar(id);
        }

        // Obtener todos los préstamos
        public Prestamo? ObtenerPorId(int id) => _repositorio.ObtenerPorId(id);
        public bool Actualizar(Prestamo prestamo)
        {
            if (prestamo.LibroId <= 0 || prestamo.UsuarioId <= 0 || prestamo.FechaDevolucionEsperada.Date < prestamo.FechaPrestamo.Date) throw new ArgumentException("Datos del préstamo inválidos.");
            return _repositorio.Actualizar(prestamo);
        }
        public List<Prestamo> ObtenerTodos()
        {
            return new List<Prestamo>(prestamos);
        }

        // Buscar préstamo por ID
        public Prestamo? BuscarPorId(int id)
        {
            return prestamos.FirstOrDefault(p => p.Id == id);
        }

        // Buscar préstamos por estado
        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            return prestamos.Where(p =>
                ObtenerEstadoActual(p) == estado).ToList();
        }

        // Ordenar por fecha límite de devolución
        public List<Prestamo> OrdenarPorFechaLimite()
        {
            return prestamos.OrderBy(p =>
                p.FechaDevolucionEsperada).ToList();
        }

        // Obtener estado actual considerando vencimientos
        private EstadoPrestamo ObtenerEstadoActual(Prestamo prestamo)
        {
            if (prestamo.FechaDevolucion.HasValue ||
                prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                return EstadoPrestamo.Devuelto;
            }

            if (prestamo.EstaVencido())
            {
                return EstadoPrestamo.Vencido;
            }

            return EstadoPrestamo.Activo;
        }

        // KPI: total de préstamos
        public int TotalPrestamos()
        {
            return _repositorio.Contar();
        }

        // KPI: préstamos activos
        public int TotalActivos()
        {
            return _repositorio.ContarActivos();
        }

        // KPI: préstamos vencidos
        public int TotalVencidos()
        {
            return BuscarPorEstado(EstadoPrestamo.Vencido).Count;
        }

        // KPI: préstamos devueltos
        public int TotalDevueltos()
        {
            return BuscarPorEstado(EstadoPrestamo.Devuelto).Count;
        }

        // KPI: promedio de días de préstamo
        public double PromedioDiasPrestamo()
        {
            if (prestamos.Count == 0)
            {
                return 0;
            }

            return prestamos.Average(p =>
            {
                DateTime fechaFinal =
                    p.FechaDevolucion ?? DateTime.Today;

                return Math.Max(0,
                    (fechaFinal.Date - p.FechaPrestamo.Date).Days);
            });
        }
    }
}
