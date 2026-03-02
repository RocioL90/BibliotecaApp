using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class CategoriaLibro
    {
        public string Nombre { get; set; }
        public CategoriaLibro() { }
        public CategoriaLibro(string nombre)
        {
            Nombre = nombre;
        }

        public static CategoriaLibro Ficcion => new CategoriaLibro("Ficcion");
        public static CategoriaLibro Maravilloso => new CategoriaLibro("Maravilloso");
        public static CategoriaLibro Tecnico => new CategoriaLibro("Tecnico");
        public static CategoriaLibro Infantil => new CategoriaLibro("Infantil");
    }
}
