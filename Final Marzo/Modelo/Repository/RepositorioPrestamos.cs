using Final_Marzo.Modelo.Repository;
using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Repository
{
    public class RepositorioPrestamos : RepositorioBase<Prestamo>
    {
        public RepositorioPrestamos() : base("prestamos.json") { }

        public override Prestamo ObtenerPorId(string id)
        {
            return ObtenerTodos().FirstOrDefault(p => p.Id == id);
        }

        public override void Actualizar(Prestamo prestamo)
        {
            var lista = ObtenerTodos();
            int index = lista.FindIndex(p => p.Id == prestamo.Id);
            if (index != -1)
            {
                lista[index] = prestamo;
                GuardarTodos(lista);
            }
        }

        protected override string ObtenerIdDeEntidad(Prestamo prestamo)
        {
            return prestamo.Id;
        }
    }
}
