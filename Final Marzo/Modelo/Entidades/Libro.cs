using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class Libro
    {
        public string ISBN { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public CategoriaLibro Categoria { get; set; }
        public bool Disponible { get; set; }

        public Libro() { }

        public Libro(string isbn, string titulo, string autor, CategoriaLibro categoria, bool disponible)
        {
            ISBN = isbn;
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
            Disponible = true;
        }
    }
}
