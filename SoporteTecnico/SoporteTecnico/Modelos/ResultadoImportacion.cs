using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// lo que sale de leer un csv: los articulos buenos y la bitacora de errores
    /// </summary>
    public class ResultadoImportacion
    {
        /// <summary>
        /// articulos que pasaron la validacion, sin codigos repetidos
        /// </summary>
        public List<ArticuloCatalogo> Articulos { get; set; } = new List<ArticuloCatalogo>();

        /// <summary>
        /// errores encontrados ej Linea 4: precio invalido
        /// </summary>
        public List<string> Errores { get; set; } = new List<string>();
    }
}

