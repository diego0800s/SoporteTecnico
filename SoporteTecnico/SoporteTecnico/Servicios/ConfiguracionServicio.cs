using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// clase que se encarga de leer y guardar el archivo appsettings.json
    /// la configuracion que se lee se queda en la propiedad Actual
    /// para que cualquier parte del programa la pueda usar
    /// </summary>
    public static class ConfiguracionServicio
    {
        // ruta del archivo json, esta en la misma carpeta que el .exe
        private static readonly string _rutaArchivo =
            Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        /// <summary>
        /// configuracion que esta cargada en este momento
        /// </summary>
        public static Configuracion Actual { get; private set; } = new Configuracion();

        /// <summary>
        /// lee el archivo appsettings.json y lo guarda en la propiedad Actual
        /// se manda llamar una sola vez al arrancar el programa
        /// </summary>
        /// <returns>la configuracion que se leyo del archivo</returns>
        public static Configuracion Cargar()
        {
            // si no existe el archivo avisamos con un error
            if (!File.Exists(_rutaArchivo))
            {
                throw new FileNotFoundException("No se encontro el archivo appsettings.json", _rutaArchivo);
            }

            // leemos todo el texto del archivo, el using cierra el archivo al terminar
            string json;
            using (StreamReader lector = new StreamReader(_rutaArchivo))
            {
                json = lector.ReadToEnd();
            }

            // convertimos el texto json a un objeto Configuracion
            Configuracion? configuracion = JsonSerializer.Deserialize<Configuracion>(json);
            if (configuracion == null)
            {
                throw new InvalidDataException("El archivo appsettings.json esta vacio o mal escrito");
            }

            Actual = configuracion;
            return Actual;
        }

        /// <summary>
        /// guarda la configuracion en el archivo appsettings.json
        /// se usa desde el panel de configuracion cuando el usuario cambia algo
        /// </summary>
        /// <param name="configuracion">los datos nuevos que se van a guardar</param>
        public static void Guardar(Configuracion configuracion)
        {
            // WriteIndented es para que el json quede ordenado en varias lineas
            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;
            string json = JsonSerializer.Serialize(configuracion, opciones);

            // escribimos el texto en el archivo, el using cierra el archivo al terminar
            using (StreamWriter escritor = new StreamWriter(_rutaArchivo, false))
            {
                escritor.Write(json);
            }

            // actualizamos la configuracion que usa el programa
            Actual = configuracion;
        }
        /// <summary>
        /// revisa que la configuracion tenga datos validos antes de guardarla
        /// </summary>
        /// <param name="configuracion">configuracion a revisar</param>
        /// <returns>el mensaje de error o un texto vacio si todo esta bien</returns>
        public static string Validar(Configuracion configuracion)
        {
            if (string.IsNullOrWhiteSpace(configuracion.NombreNegocio))
            {
                return "El nombre del negocio es obligatorio";
            }

            // la tasa se guarda como 0.16 asi que debe estar entre 0 y 1
            if (configuracion.TasaImpuesto < 0 || configuracion.TasaImpuesto > 1)
            {
                return "El impuesto debe estar entre 0 y 100";
            }

            if (TimeSpan.Parse(configuracion.HoraApertura) >= TimeSpan.Parse(configuracion.HoraCierre))
            {
                return "La hora de apertura debe ser antes de la de cierre";
            }

            if (string.IsNullOrWhiteSpace(configuracion.CadenaConexion))
            {
                return "La cadena de conexion es obligatoria";
            }

            return "";
        }
    }
}
