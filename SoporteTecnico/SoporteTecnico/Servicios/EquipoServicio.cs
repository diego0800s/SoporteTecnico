using System;
using System.Collections.Generic;
using System.Text;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// clase con las reglas de negocio de los equipos
    /// </summary>
    public static class EquipoServicio
    {
        /// <summary>
        /// revisa que los datos del equipo esten bien antes de guardarlo
        /// </summary>
        /// <param name="equipo">equipo a revisar</param>
        /// <returns>el mensaje de error o un texto vacio si todo esta bien</returns>
        public static string Validar(Equipo equipo)
        {
            // el equipo tiene que ser de un cliente
            if (equipo.ClienteId <= 0)
            {
                return "Selecciona un cliente";
            }

            // solo hay dos tipos de equipo
            if (equipo.Tipo != "Laptop" && equipo.Tipo != "Escritorio")
            {
                return "El tipo debe ser Laptop o Escritorio";
            }

            if (string.IsNullOrWhiteSpace(equipo.Marca))
            {
                return "La marca es obligatoria";
            }

            if (string.IsNullOrWhiteSpace(equipo.Modelo))
            {
                return "El modelo es obligatorio";
            }

            return "";
        }
    }
}
