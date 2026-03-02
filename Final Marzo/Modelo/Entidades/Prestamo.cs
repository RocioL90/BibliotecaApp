using Final_Marzo.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class Prestamo
    {
        public string Id { get; set; }
        public string DNISocio { get; set; }
        public List<string> ISBNLibros { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public decimal CostoTotal { get; set; }
        public EstadoPrestamo Estado { get; set; }

        public Prestamo() 
        {
            ISBNLibros = new List<string>();
        }

        public Prestamo(string dniSocio, List<string> isbnLibros, DateTime fechaPrestamo, DateTime fechaDevolucion, decimal costoTotal)
        {
            Id = Guid.NewGuid().ToString(); //Guid es una clase que genera identificadores unicos y new guid genera uno nuevo y unico.
            DNISocio = dniSocio;
            ISBNLibros = isbnLibros;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucion = fechaDevolucion;
            CostoTotal = costoTotal;
            Estado = EstadoPrestamo.Activo;
        }
    }
}
