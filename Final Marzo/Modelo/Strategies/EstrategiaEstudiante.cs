using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Strategies
{
    public class EstrategiaEstudiante : IEstrategiaSocio
    {
        public string TipoSocio => "Estudiante";
        public int MaximoDias => 21;
        public int MaximoLibros => 4;
        public decimal CalcularCosto(int cantidadLibros)
        {
            return 200 * cantidadLibros;
        }
    }
}
