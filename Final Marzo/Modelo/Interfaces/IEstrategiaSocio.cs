using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Interfaces
{
    public interface IEstrategiaSocio
    {
        string TipoSocio { get; }
        int MaximoDias { get; }
        int MaximoLibros { get; }
        decimal CalcularCosto(int cantidadLibros);
    }
}
