using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// tecnico que atiende las ordenes
    /// </summary>
    public class Tecnico
    {
        /// <summary>
        /// numero del tecnico
        /// </summary>
        public int TecnicoId { get; set; }

        /// <summary>
        /// nombre del tecnico
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// 1 activo 0 baja
        /// </summary>
        public int Activo { get; set; }

        /// <summary>
        /// constructor con todos los datos
        /// </summary>
        public Tecnico(int tecnicoId, string nombre, int activo)
        {
            TecnicoId = tecnicoId;
            Nombre = nombre;
            Activo = activo;
        }
    }
}
