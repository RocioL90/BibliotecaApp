using Modelo.Entidades;
using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Observers
{
    public class ObserverAuditoria : IObservador
    {
        private List<string> _registros = new List<string>();

        public void Actualizar(Prestamo prestamo)
        {
            string registro = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}]" +
                              $"Préstamo confirmado - " +                             
                              $"Socio: {prestamo.DNISocio}, " +
                              $"Libros: {string.Join(", ", prestamo.ISBNLibros)}, " +                              
                              $"Costo: ${prestamo.CostoTotal}";
            _registros.Add(registro);
            Console.WriteLine(registro);
        }

        public List<string> ObtenerRegistros()
        {
            return _registros;
        }
    }
}
