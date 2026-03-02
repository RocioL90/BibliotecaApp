using Config;
using Modelo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Final_Marzo.Modelo.Repository
{
    public abstract class RepositorioBase<T> : IRepositorio<T>
    {
        protected string _rutaArchivo;

        public RepositorioBase(string nombreArchivo)
        {
            string carpeta = ConfiguracionSistema.Instancia.RutaArchivos;

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            _rutaArchivo = Path.Combine(carpeta, nombreArchivo);
        }

        public List<T> ObtenerTodos()
        {
            try
            {
                if (!File.Exists(_rutaArchivo))
                    return new List<T>();

                string json = File.ReadAllText(_rutaArchivo);
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer archivo: {ex.Message}");
                return new List<T>();
            }
        }

        protected void GuardarTodos(List<T> lista)
        {
            try
            {
                string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(_rutaArchivo, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar archivo: {ex.Message}");
            }
        }

        public void Guardar(T entidad)
        {
            var lista = ObtenerTodos();
            lista.Add(entidad);
            GuardarTodos(lista);
        }

        public void Eliminar(string id)
        {
            var lista = ObtenerTodos();
            lista.RemoveAll(e => ObtenerIdDeEntidad(e) == id);
            GuardarTodos(lista);
        }

        public abstract T ObtenerPorId(string id);
        public abstract void Actualizar(T entidad);
        protected abstract string ObtenerIdDeEntidad(T entidad);
    }
}
