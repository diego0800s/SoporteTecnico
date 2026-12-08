using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Datos
{
    /// <summary>
    /// clase que se encarga de todo lo de la tabla Clientes en SQL Server
    /// agregar, consultar, buscar, actualizar y dar de baja
    /// todas las consultas usan parametros para evitar inyeccion SQL
    /// </summary>
    public static class ClienteRepositorio
    {
        /// <summary>
        /// obtiene todos los clientes activos de la base de datos
        /// </summary>
        /// <returns>lista con los clientes activos</returns>
        public static List<Cliente> ObtenerClientes()
        {
            List<Cliente> clientes = new List<Cliente>();
            string consulta = "SELECT ClienteId, Nombre, Telefono, EsMiembro, Activo FROM Clientes WHERE Activo = 1";

            // el using cierra la conexion solo aunque haya un error
            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    // recorremos cada fila y la convertimos en un objeto Cliente
                    while (lector.Read())
                    {
                        clientes.Add(LeerCliente(lector));
                    }
                }
            }
            return clientes;
        }

        /// <summary>
        /// busca clientes activos por nombre o telefono
        /// se usa para la busqueda en tiempo real mientras el usuario escribe
        /// </summary>
        /// <param name="texto">lo que escribio el usuario en el cuadro de busqueda</param>
        /// <returns>lista con los clientes que coinciden</returns>
        public static List<Cliente> BuscarClientes(string texto)
        {
            List<Cliente> clientes = new List<Cliente>();
            string consulta = "SELECT ClienteId, Nombre, Telefono, EsMiembro, Activo FROM Clientes " +
                              "WHERE Activo = 1 AND (Nombre LIKE @texto OR Telefono LIKE @texto)";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                // los % sirven para buscar el texto en cualquier parte del nombre
                comando.Parameters.AddWithValue("@texto", "%" + texto + "%");
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        clientes.Add(LeerCliente(lector));
                    }
                }
            }
            return clientes;
        }

        /// <summary>
        /// obtiene un cliente por su numero
        /// </summary>
        /// <param name="clienteId">numero del cliente a buscar</param>
        /// <returns>el cliente encontrado o null si no existe</returns>
        public static Cliente? ObtenerClientePorId(int clienteId)
        {
            Cliente? cliente = null;
            string consulta = "SELECT ClienteId, Nombre, Telefono, EsMiembro, Activo FROM Clientes WHERE ClienteId = @clienteId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@clienteId", clienteId);
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        cliente = LeerCliente(lector);
                    }
                }
            }
            return cliente;
        }

        /// <summary>
        /// agrega un cliente nuevo, el ClienteId lo pone la base de datos
        /// </summary>
        /// <param name="cliente">cliente con los datos a guardar</param>
        /// <returns>true si se guardo</returns>
        public static bool AgregarCliente(Cliente cliente)
        {
            string consulta = "INSERT INTO Clientes (Nombre, Telefono, EsMiembro, Activo) " +
                              "VALUES (@nombre, @telefono, @esMiembro, 1)";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@esMiembro", cliente.EsMiembro);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// actualiza el nombre telefono y membresia de un cliente
        /// </summary>
        /// <param name="cliente">cliente con los datos nuevos</param>
        /// <returns>true si se actualizo</returns>
        public static bool ActualizarCliente(Cliente cliente)
        {
            string consulta = "UPDATE Clientes SET Nombre = @nombre, Telefono = @telefono, EsMiembro = @esMiembro " +
                              "WHERE ClienteId = @clienteId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@esMiembro", cliente.EsMiembro);
                comando.Parameters.AddWithValue("@clienteId", cliente.ClienteId);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// da de baja un cliente sin borrarlo (baja logica)
        /// solo cambia Activo a 0 para no perder su historial de ordenes
        /// </summary>
        /// <param name="clienteId">numero del cliente a dar de baja</param>
        /// <returns>true si se dio de baja</returns>
        public static bool DarDeBajaCliente(int clienteId)
        {
            string consulta = "UPDATE Clientes SET Activo = 0 WHERE ClienteId = @clienteId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@clienteId", clienteId);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// convierte la fila actual del lector en un objeto Cliente
        /// se usa en varios metodos para no repetir el mismo codigo
        /// </summary>
        /// <param name="lector">lector posicionado en la fila a leer</param>
        /// <returns>el cliente con los datos de la fila</returns>
        private static Cliente LeerCliente(SqlDataReader lector)
        {
            int clienteId = lector.GetInt32(0);
            string nombre = lector.GetString(1);
            string telefono = lector.GetString(2);
            int esMiembro = lector.GetInt32(3);
            int activo = lector.GetInt32(4);
            return new Cliente(clienteId, nombre, telefono, esMiembro, activo);
        }
    }
}

