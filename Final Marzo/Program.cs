using Controlador;
using Modelo.Entidades;
using Modelo.Interfaces;
using Modelo.Observers;
using Modelo.Repository;
using Modelo.Services;
using Modelo.Strategies;
using Microsoft.VisualBasic.ApplicationServices;
using Final_Marzo.Vista;


namespace Program
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Repositorios - Prepara los objetos que van a leer y escribir los archivos JSON.
            var repositorioLibros = new RepositorioLibros();
            var repositorioSocios = new RepositorioSocios();
            var repositorioPrestamos = new RepositorioPrestamos();

            // 2. Observers - Les dice a los observers "cuando pase algo, avisale a estos dos"
            var gestorEventos = new GestorEventos();
            gestorEventos.Suscribir(new ObservadorEmail());
            gestorEventos.Suscribir(new ObserverAuditoria());

            // 3. Estrategias - Crea las 3 estrategias posibles para pasarselas al controlador.
            var estrategias = new IEstrategiaSocio[]
            {
                new EstrategiaEstandar(),
                new EstrategiaPremium(),
                new EstrategiaEstudiante()
            };

            // 4. Service - El service necesita los repositorios y el gestos de eventos para funcionar.
            var prestamoService = new PrestamoService(
                repositorioPrestamos,
                repositorioLibros,
                gestorEventos
            );

            // 5. Controller - El controler recibe todo lo que necesita para coordinar.
            var controller = new PrestamoController(
                repositorioSocios,
                repositorioLibros,
                prestamoService,
                estrategias
            );

            // 6. Abrir formulario principal - Le pasa el controller al formulario y abre la ventana.
            Application.Run(new Form1(controller));
        }
    }
}