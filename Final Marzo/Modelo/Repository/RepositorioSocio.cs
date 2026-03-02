using Final_Marzo.Modelo.Repository;
using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Repository
{
    public class RepositorioSocios : RepositorioBase<Socio>
    {
        public RepositorioSocios() : base("socios.json") { }

        public override Socio ObtenerPorId(string dni)
        {
            return ObtenerTodos().FirstOrDefault(s => s.DNI == dni);
        }

        public override void Actualizar(Socio socio)
        {
            var lista = ObtenerTodos();
            int index = lista.FindIndex(s => s.DNI == socio.DNI);
            if (index != -1)
            {
                lista[index] = socio;
                GuardarTodos(lista);
            }
        }

        protected override string ObtenerIdDeEntidad(Socio socio)
        {
            return socio.DNI;
        }
    }
}
