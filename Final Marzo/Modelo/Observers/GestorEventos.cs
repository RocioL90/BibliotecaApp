using Modelo.Entidades;
using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Observers
{
    public class GestorEventos
    {
        private List<IObservador> _observadores = new List<IObservador>();
        public void Suscribir(IObservador observador)
        {
            _observadores.Add(observador);
        }
        public void Desuscribir(IObservador observador)
        {
            _observadores.Remove(observador);
        }
        public void NotificarTodos(Prestamo prestamo)
        {
            foreach (var observador in _observadores)
            {
                observador.Actualizar(prestamo);
            }
        }
    }
}
