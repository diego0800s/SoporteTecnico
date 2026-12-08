using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Datos
{
    /// <summary>
    /// clase que se encarga de todo lo de la tabla Equipos en SQL Server
    /// todas las consultas usan parametros para evitar inyeccion SQL
    /// </summary>
    public static class EquipoRepositorio
    {
        /// <summary>
        /// obtiene los equipos activos de un cliente
        /// </summary>
        /// <param name="clienteId">numero del cliente</param>
        /// <returns>lista con los equipos del cliente</returns>
        public static List<Equipo> ObtenerEquiposPorCliente(int clienteId)
        {
            List<Equipo> equipos = new List<Equipo>();
            string consulta = "SELECT EquipoId, ClienteId, Tipo, Marca, Modelo, Activo FROM Equipos " +
                              "WHERE Activo = 1 AND ClienteId = @clienteId";

            // el using cierra la conexion solo aunque haya un error
            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@clienteId", clienteId);
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    // recorremos cada fila y la convertimos en un objeto Equipo
                    while (lector.Read())
                    {
                        int equipoId = lector.GetInt32(0);
                        int idCliente = lector.GetInt32(1);
                        string tipo = lector.GetString(2);
                        string marca = lector.GetString(3);
                        string modelo = lector.GetString(4);
                        int activo = lector.GetInt32(5);
                        equipos.Add(new Equipo(equipoId, idCliente, tipo, marca, modelo, activo));
                    }
                }
            }
            return equipos;
        }

        /// <summary>
        /// agrega un equipo nuevo, el EquipoId lo pone la base de datos
        /// </summary>
        /// <param name="equipo">equipo con los datos a guardar</param>
        /// <returns>true si se guardo</returns>
        public static bool AgregarEquipo(Equipo equipo)
        {
            string consulta = "INSERT INTO Equipos (ClienteId, Tipo, Marca, Modelo, Activo) " +
                              "VALUES (@clienteId, @tipo, @marca, @modelo, 1)";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@clienteId", equipo.ClienteId);
                comando.Parameters.AddWithValue("@tipo", equipo.Tipo);
                comando.Parameters.AddWithValue("@marca", equipo.Marca);
                comando.Parameters.AddWithValue("@modelo", equipo.Modelo);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// actualiza el tipo marca y modelo de un equipo
        /// </summary>
        /// <param name="equipo">equipo con los datos nuevos</param>
        /// <returns>true si se actualizo</returns>
        public static bool ActualizarEquipo(Equipo equipo)
        {
            string consulta = "UPDATE Equipos SET Tipo = @tipo, Marca = @marca, Modelo = @modelo " +
                              "WHERE EquipoId = @equipoId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@tipo", equipo.Tipo);
                comando.Parameters.AddWithValue("@marca", equipo.Marca);
                comando.Parameters.AddWithValue("@modelo", equipo.Modelo);
                comando.Parameters.AddWithValue("@equipoId", equipo.EquipoId);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// da de baja un equipo sin borrarlo (baja logica)
        /// </summary>
        /// <param name="equipoId">numero del equipo a dar de baja</param>
        /// <returns>true si se dio de baja</returns>
        public static bool DarDeBajaEquipo(int equipoId)
        {
            string consulta = "UPDATE Equipos SET Activo = 0 WHERE EquipoId = @equipoId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@equipoId", equipoId);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }
    }
}

