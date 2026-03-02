using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Config
{
    public class ConfiguracionSistema
    {
        private static ConfiguracionSistema _instancia;
        private static readonly object _lock = new object();

        public string RutaArchivos { get; private set; }
        public string NombreBiblioteca { get; private set; }

        private ConfiguracionSistema()
        {
            NombreBiblioteca = "Biblioteca Central";
            RutaArchivos = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),//Ruta donde se guardan los JSON. obtiene la ruta de la carpeta **Mis Documentos** de la computadora.
                "BibliotecaApp" //le agrega la carpeta `BibliotecaApp` al final. El resultado sería: C: \Users\TuNombre\Documents\BibliotecaApp

            );
        }

        public static ConfiguracionSistema Instancia
        {
            get
            {
                lock (_lock)
                {
                    if (_instancia == null)
                        _instancia = new ConfiguracionSistema();
                    return _instancia;

                }
            }
        }
    }
}
