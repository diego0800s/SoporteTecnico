using System;
using System.Collections.Generic;
using System.Text;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// reglas del tablero: que ordenes se ven y de que color
    /// </summary>
    public static class TableroServicio
    {
        /// <summary>
        /// regresa solo las ordenes activas (Pendiente o En Proceso)
        /// </summary>
        public static List<Orden> FiltrarActivas(List<Orden> ordenes)
        {
            List<Orden> activas = new List<Orden>();
            foreach (Orden orden in ordenes)
            {
                if (orden.Estatus == "Pendiente" || orden.Estatus == "En Proceso")
                {
                    activas.Add(orden);
                }
            }
            return activas;
        }

        /// <summary>
        /// color de la fila, las express van en rojo por ser urgentes
        /// </summary>
        public static Color ObtenerColor(Orden orden)
        {
            if (orden.TipoServicio == "Express")
            {
                return Color.LightCoral;
            }
            if (orden.Estatus == "Pendiente")
            {
                return Color.LightYellow;
            }
            if (orden.Estatus == "En Proceso")
            {
                return Color.LightSkyBlue;
            }
            return Color.White;
        }
    }
}
