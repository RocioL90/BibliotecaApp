using Final_Marzo.Modelo.Repository;
using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Repository
{
    public class RepositorioLibros : RepositorioBase<Libro>
    {
        public RepositorioLibros() : base("libros.json") { }

        public override Libro ObtenerPorId(string isbn)
        {
            return ObtenerTodos().FirstOrDefault(l => l.ISBN == isbn);
        }

        public override void Actualizar(Libro libro)
        {
            var lista = ObtenerTodos();
            int index = lista.FindIndex(l => l.ISBN == libro.ISBN);
            if (index != -1)
            {
                lista[index] = libro;
                GuardarTodos(lista);
            }
        }

        protected override string ObtenerIdDeEntidad(Libro libro)
        {
            return libro.ISBN;
        }
    }
}
