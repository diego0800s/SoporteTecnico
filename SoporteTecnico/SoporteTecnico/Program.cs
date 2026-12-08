using SoporteTecnico.Formularios;
using SoporteTecnico.Servicios;

namespace SoporteTecnico
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // leemos el appsettings.json antes de abrir la ventana
            ConfiguracionServicio.Cargar();

            // el programa arranca con el idioma que dice el json
            IdiomaServicio.CambiarIdioma(ConfiguracionServicio.Actual.Idioma);

            Application.Run(new FormularioPrincipal());
        }
    }
}
