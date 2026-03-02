using Final_Marzo.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class Socio
    {
        public string DNI { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public TipoSocio Tipo { get; set; }

        public Socio () { }

        public Socio(string dni, string nombreCompleto, string email, TipoSocio tipo)
        {
            DNI = dni;
            NombreCompleto = nombreCompleto;
            Email = email;
            Tipo = tipo;
        }
    }
}
