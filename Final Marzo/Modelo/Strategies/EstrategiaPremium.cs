using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Strategies
{
    public class EstrategiaPremium : IEstrategiaSocio
    {
        public string TipoSocio => "Premium";
        public int MaximoDias => 30;
        public int MaximoLibros => 5;
        public decimal CalcularCosto(int cantidadLibros)
        {
            return 0;
        }
    }
}
