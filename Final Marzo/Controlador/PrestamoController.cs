using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelo.Entidades;
using Modelo.Interfaces;
using Modelo.Services;
using Modelo.Repository;

namespace Controlador
{
    public class PrestamoController
    {
        private readonly IRepositorio<Socio> _repositorioSocios;
        private readonly IRepositorio<Libro> _repositorioLibros;
        private readonly PrestamoService _prestamoService;
        private readonly IEstrategiaSocio[] _estrategias;

        public PrestamoController(
            IRepositorio<Socio> repositorioSocios,
            IRepositorio<Libro> repositorioLibros,
            PrestamoService prestamoService,
            IEstrategiaSocio[] estrategias)
        {
            _repositorioSocios = repositorioSocios;
            _repositorioLibros = repositorioLibros;
            _prestamoService = prestamoService;
            _estrategias = estrategias;
        }

        public Socio BuscarSocio(string dni)
        {
            return _repositorioSocios.ObtenerPorId(dni);
        }

        public void CrearSocio(Socio socio)
        {
            _repositorioSocios.Guardar(socio);
        }

        public Libro BuscarLibro(string isbn)
        {
            return _repositorioLibros.ObtenerPorId(isbn);
        }

        public void CrearLibro(Libro libro)
        {
            _repositorioLibros.Guardar(libro);
        }

        public IEstrategiaSocio ObtenerEstrategia(string tipoSocio)
        {
            return _estrategias.FirstOrDefault(e => e.TipoSocio == tipoSocio);
        }

        public Prestamo ConfirmarPrestamo(Socio socio, List<Libro> libros)
        {
            IEstrategiaSocio estrategia = ObtenerEstrategia(socio.Tipo.Nombre);

            if (estrategia == null)
                throw new Exception($"No se encontró estrategia para el tipo de socio {socio.Tipo.Nombre}");

            return _prestamoService.ConfirmarPrestamo(socio, libros, estrategia);
        }

        public List<Libro> ObtenerLibros()
        {
            return _repositorioLibros.ObtenerTodos();
        }

        public List<Socio> ObtenerSocios()
        {
            return _repositorioSocios.ObtenerTodos();
        }
    }
}

