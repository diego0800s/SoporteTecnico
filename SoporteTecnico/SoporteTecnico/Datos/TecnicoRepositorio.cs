using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Datos
{
    /// <summary>
    /// consultas de la tabla Tecnicos
    /// </summary>
    public static class TecnicoRepositorio
    {
        /// <summary>
        /// obtiene los tecnicos activos
        /// </summary>
        public static List<Tecnico> ObtenerTecnicos()
        {
            List<Tecnico> tecnicos = new List<Tecnico>();
            string consulta = "SELECT TecnicoId, Nombre, Activo FROM Tecnicos WHERE Activo = 1";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        tecnicos.Add(new Tecnico(lector.GetInt32(0), lector.GetString(1), lector.GetInt32(2)));
                    }
                }
            }
            return tecnicos;
        }
    }
}
