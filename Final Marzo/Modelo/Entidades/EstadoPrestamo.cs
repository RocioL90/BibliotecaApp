using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Marzo.Modelo.Entidades
{
   public class EstadoPrestamo
    {
        public string Nombre { get; set; }
        public EstadoPrestamo() { }
        public EstadoPrestamo(string nombre)
        {
            Nombre = nombre;
        }   

        public static EstadoPrestamo Activo => new EstadoPrestamo("Activo");
        public static EstadoPrestamo Devuelto => new EstadoPrestamo("Devuelto");
         public static EstadoPrestamo Vencido => new EstadoPrestamo("Vencido");
    }
}
