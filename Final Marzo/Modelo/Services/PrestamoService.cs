using Modelo.Entidades;
using Modelo.Interfaces;
using Modelo.Observers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelo.Repository;

namespace Modelo.Services
{   
    
        public class PrestamoService
        {
            private readonly IRepositorio<Prestamo> _repositorioPrestamos;
            private readonly IRepositorio<Libro> _repositorioLibros;
            private readonly GestorEventos _gestorEventos;

            public PrestamoService(
                IRepositorio<Prestamo> repositorioPrestamos,
                IRepositorio<Libro> repositorioLibros,
                GestorEventos gestorEventos)
            {
                _repositorioPrestamos = repositorioPrestamos;
                _repositorioLibros = repositorioLibros;
                _gestorEventos = gestorEventos;
            }

            public Prestamo ConfirmarPrestamo(Socio socio, List<Libro> libros, IEstrategiaSocio estrategia)
            {
                // 1. Validaciones
                if (libros.Count == 0)
                    throw new Exception("Debe agregar al menos un libro.");

                if (libros.Count > estrategia.MaximoLibros)
                    throw new Exception($"El socio {socio.Tipo.Nombre} solo puede llevar {estrategia.MaximoLibros} libros.");

                foreach (var libro in libros)
                {
                    if (!libro.Disponible)
                        throw new Exception($"El libro '{libro.Titulo}' no está disponible.");
                }

                // 2. Calcular costo y fecha de devolución
                decimal costo = estrategia.CalcularCosto(libros.Count);
                DateTime fechaDevolucion = DateTime.Now.AddDays(estrategia.MaximoDias);

                // 3. Crear el préstamo
                var prestamo = new Prestamo(
                    socio.DNI,
                    libros.Select(l => l.ISBN).ToList(),
                    DateTime.Now,
                    fechaDevolucion,
                    costo
                );

                // 4. Marcar libros como no disponibles
                foreach (var libro in libros)
                {
                    libro.Disponible = false;
                    _repositorioLibros.Actualizar(libro);
                }

                // 5. Guardar el préstamo
                _repositorioPrestamos.Guardar(prestamo);

                // 6. Notificar observers
                _gestorEventos.NotificarTodos(prestamo);

                return prestamo;
            }

            public List<Prestamo> ObtenerTodos()
            {
                return _repositorioPrestamos.ObtenerTodos();
            }

            public Prestamo ObtenerPorId(string id)
            {
                return _repositorioPrestamos.ObtenerPorId(id);
            }
        }
    
}

