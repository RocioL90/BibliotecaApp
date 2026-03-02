using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Interfaces
{
   public interface IRepositorio<T>
    {
        void Guardar(T entidad);
        T ObtenerPorId(string id);
        List<T> ObtenerTodos();
        void Actualizar(T entidad);
        void Eliminar(string id);

    }
}
