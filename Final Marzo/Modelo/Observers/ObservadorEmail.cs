using Modelo.Entidades;
using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Modelo.Observers
{
    public class ObservadorEmail : IObservador
    {
        public void Actualizar(Prestamo prestamo)
        {
            MessageBox.Show(
                $"Email enviado al socio {prestamo.DNISocio}\n" +
                $"Libros: {string.Join(", ", prestamo.ISBNLibros)}\n" +
                $"Fecha de devolución: {prestamo.FechaDevolucion:dd//MM/yyyy}\n" +
                $"Costo total: ${prestamo.CostoTotal}",
                "Notificacion de Prestamo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
        }
    }
}
