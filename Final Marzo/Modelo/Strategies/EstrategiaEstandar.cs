using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Strategies
{
    public class EstrategiaEstandar : IEstrategiaSocio
    {
        public string TipoSocio => "Estandar";
        public int MaximoDias => 14;
        public int MaximoLibros => 3;
        public decimal CalcularCosto(int cantidadLibros)
        {
            return 500 * cantidadLibros;
        }
    }
}
