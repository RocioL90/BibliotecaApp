using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Marzo.Modelo.Entidades
{
    public class TipoSocio
    {
        public string Nombre { get; set; }
        public TipoSocio() { }
        public TipoSocio(string nombre)
        {
            Nombre = nombre;
        }

        public static TipoSocio Estandar => new TipoSocio("Estandar");
        public static TipoSocio Premium => new TipoSocio("Premium");
        public static TipoSocio Estudiante => new TipoSocio("Estudiante");

    }
}
