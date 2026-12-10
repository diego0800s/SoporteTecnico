using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// lectura y escritura de archivos csv
    /// </summary>
    public static class CsvServicio
    {
        /// <summary>
        /// lee el csv del catalogo linea por linea, limpia, valida y quita repetidos
        /// formato esperado: Codigo,Nombre,Precio (la primera linea es el encabezado)
        /// </summary>
        public static ResultadoImportacion LeerCatalogo(string ruta)
        {
            ResultadoImportacion resultado = new ResultadoImportacion();

            // el diccionario sirve para detectar codigos repetidos en el archivo
            Dictionary<string, ArticuloCatalogo> porCodigo = new Dictionary<string, ArticuloCatalogo>();

            using (StreamReader lector = new StreamReader(ruta))
            {
                int numeroLinea = 0;
                string? linea;
                while ((linea = lector.ReadLine()) != null)
                {
                    numeroLinea++;

                    // la primera linea es el encabezado y las vacias se brincan
                    if (numeroLinea == 1 || linea.Trim() == "")
                    {
                        continue;
                    }

                    string[] partes = linea.Split(',');
                    if (partes.Length != 3)
                    {
                        resultado.Errores.Add("Linea " + numeroLinea + ": debe tener 3 columnas (Codigo,Nombre,Precio)");
                        continue;
                    }

                    string codigo = LimpiarTexto(partes[0]).Replace(" ", "").ToUpper();
                    string nombre = LimpiarTexto(partes[1]);
                    string textoPrecio = partes[2].Replace("$", "").Trim();

                    if (codigo == "")
                    {
                        resultado.Errores.Add("Linea " + numeroLinea + ": el codigo esta vacio");
                        continue;
                    }
                    if (nombre == "")
                    {
                        resultado.Errores.Add("Linea " + numeroLinea + ": el nombre esta vacio");
                        continue;
                    }

                    // el precio se lee con punto decimal sin importar la configuracion de windows
                    if (!decimal.TryParse(textoPrecio, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal precio) || precio < 0)
                    {
                        resultado.Errores.Add("Linea " + numeroLinea + ": precio invalido (" + partes[2].Trim() + ")");
                        continue;
                    }

                    // si el codigo ya venia antes en el archivo se queda el ultimo
                    if (porCodigo.ContainsKey(codigo))
                    {
                        resultado.Errores.Add("Linea " + numeroLinea + ": el codigo " + codigo + " esta repetido, se usa este precio");
                    }
                    porCodigo[codigo] = new ArticuloCatalogo(codigo, nombre, precio);
                }
            }

            resultado.Articulos = porCodigo.Values.ToList();
            return resultado;
        }

        /// <summary>
        /// quita caracteres raros, solo deja letras numeros espacios y - . _ ( )
        /// </summary>
        public static string LimpiarTexto(string texto)
        {
            string limpio = "";
            foreach (char c in texto)
            {
                if (char.IsLetterOrDigit(c) || " -._()".Contains(c))
                {
                    limpio = limpio + c;
                }
            }
            return limpio.Trim();
        }

        /// <summary>
        /// guarda en un csv el reporte de las ordenes finalizadas
        /// </summary>
        /// <param name="ordenes">todas las ordenes, aqui se filtran las finalizadas</param>
        /// <param name="ruta">archivo donde se guarda</param>
        /// <returns>cuantas ordenes se exportaron</returns>
        public static int ExportarOrdenesFinalizadas(List<Orden> ordenes, string ruta)
        {
            int cantidad = 0;
            using (StreamWriter escritor = new StreamWriter(ruta))
            {
                escritor.WriteLine("Orden,Cliente,Tecnico,Fecha,Tipo,Subtotal,IVA,Total");
                foreach (Orden orden in ordenes)
                {
                    if (orden.Estatus != "Finalizada")
                    {
                        continue;
                    }
                    cantidad++;
                    escritor.WriteLine(orden.OrdenId + "," +
                        orden.NombreCliente + "," +
                        orden.NombreTecnico + "," +
                        orden.FechaInicio.ToString("yyyy-MM-dd HH:mm") + "," +
                        orden.TipoServicio + "," +
                        orden.Subtotal.ToString(CultureInfo.InvariantCulture) + "," +
                        orden.Impuesto.ToString(CultureInfo.InvariantCulture) + "," +
                        orden.Total.ToString(CultureInfo.InvariantCulture));
                }
            }
            return cantidad;
        }
    }
}
