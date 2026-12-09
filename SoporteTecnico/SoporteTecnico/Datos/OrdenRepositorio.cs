using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Datos
{
    /// <summary>
    /// consultas de las tablas Ordenes y DetalleOrden
    /// </summary>
    public static class OrdenRepositorio
    {
        // select comun para no repetirlo, trae el nombre del cliente y del tecnico
        private const string SelectOrdenes =
            "SELECT o.OrdenId, o.ClienteId, c.Nombre, o.EquipoId, o.TecnicoId, t.Nombre, " +
            "o.FechaInicio, o.FechaFin, o.TipoServicio, o.Diagnostico, o.Estatus, " +
            "o.Subtotal, o.Impuesto, o.Total " +
            "FROM Ordenes o " +
            "INNER JOIN Clientes c ON c.ClienteId = o.ClienteId " +
            "INNER JOIN Tecnicos t ON t.TecnicoId = o.TecnicoId ";

        /// <summary>
        /// obtiene todas las ordenes, las mas nuevas primero
        /// </summary>
        public static List<Orden> ObtenerOrdenes()
        {
            List<Orden> ordenes = new List<Orden>();
            string consulta = SelectOrdenes + "ORDER BY o.FechaInicio DESC";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        ordenes.Add(LeerOrden(lector));
                    }
                }
            }
            return ordenes;
        }

        /// <summary>
        /// obtiene las ordenes de un tecnico en un dia, sirve para revisar choques
        /// </summary>
        public static List<Orden> ObtenerOrdenesDeTecnicoPorDia(int tecnicoId, DateTime fecha)
        {
            List<Orden> ordenes = new List<Orden>();
            string consulta = SelectOrdenes +
                "WHERE o.TecnicoId = @tecnicoId AND CAST(o.FechaInicio AS DATE) = @fecha";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@tecnicoId", tecnicoId);
                comando.Parameters.AddWithValue("@fecha", fecha.Date);
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        ordenes.Add(LeerOrden(lector));
                    }
                }
            }
            return ordenes;
        }

        /// <summary>
        /// obtiene los servicios y refacciones de una orden
        /// </summary>
        public static List<DetalleOrden> ObtenerDetalles(int ordenId)
        {
            List<DetalleOrden> detalles = new List<DetalleOrden>();
            string consulta = "SELECT d.Codigo, c.Nombre, d.Cantidad, d.PrecioUnitario " +
                              "FROM DetalleOrden d INNER JOIN Catalogo c ON c.Codigo = d.Codigo " +
                              "WHERE d.OrdenId = @ordenId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@ordenId", ordenId);
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        detalles.Add(new DetalleOrden(lector.GetString(0), lector.GetString(1),
                            lector.GetInt32(2), lector.GetDecimal(3)));
                    }
                }
            }
            return detalles;
        }

        /// <summary>
        /// guarda la orden y sus detalles en una transaccion
        /// si algo falla no se guarda nada
        /// </summary>
        /// <returns>el numero de la orden</returns>
        public static int GuardarOrden(Orden orden, List<DetalleOrden> detalles)
        {
            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            {
                conexion.Open();
                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int ordenId = orden.OrdenId;

                        if (ordenId == 0)
                        {
                            // orden nueva, SCOPE_IDENTITY regresa el numero que se acaba de crear
                            string insertar = "INSERT INTO Ordenes (ClienteId, EquipoId, TecnicoId, FechaInicio, FechaFin, " +
                                "TipoServicio, Diagnostico, Estatus, Subtotal, Impuesto, Total) VALUES " +
                                "(@clienteId, @equipoId, @tecnicoId, @fechaInicio, @fechaFin, " +
                                "@tipoServicio, @diagnostico, @estatus, @subtotal, @impuesto, @total); " +
                                "SELECT SCOPE_IDENTITY();";
                            using (SqlCommand comando = new SqlCommand(insertar, conexion, transaccion))
                            {
                                AgregarParametros(comando, orden);
                                ordenId = Convert.ToInt32(comando.ExecuteScalar());
                            }
                        }
                        else
                        {
                            string actualizar = "UPDATE Ordenes SET ClienteId = @clienteId, EquipoId = @equipoId, " +
                                "TecnicoId = @tecnicoId, FechaInicio = @fechaInicio, FechaFin = @fechaFin, " +
                                "TipoServicio = @tipoServicio, Diagnostico = @diagnostico, Estatus = @estatus, " +
                                "Subtotal = @subtotal, Impuesto = @impuesto, Total = @total WHERE OrdenId = @ordenId";
                            using (SqlCommand comando = new SqlCommand(actualizar, conexion, transaccion))
                            {
                                AgregarParametros(comando, orden);
                                comando.Parameters.AddWithValue("@ordenId", ordenId);
                                comando.ExecuteNonQuery();
                            }

                            // se borran los detalles viejos y abajo se vuelven a meter
                            using (SqlCommand comando = new SqlCommand("DELETE FROM DetalleOrden WHERE OrdenId = @ordenId", conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@ordenId", ordenId);
                                comando.ExecuteNonQuery();
                            }
                        }

                        foreach (DetalleOrden detalle in detalles)
                        {
                            string insertarDetalle = "INSERT INTO DetalleOrden (OrdenId, Codigo, Cantidad, PrecioUnitario) " +
                                                     "VALUES (@ordenId, @codigo, @cantidad, @precio)";
                            using (SqlCommand comando = new SqlCommand(insertarDetalle, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@ordenId", ordenId);
                                comando.Parameters.AddWithValue("@codigo", detalle.Codigo);
                                comando.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                                comando.Parameters.AddWithValue("@precio", detalle.PrecioUnitario);
                                comando.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();
                        return ordenId;
                    }
                    catch
                    {
                        // si algo fallo se deshace todo
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// cambia solo el estatus de una orden
        /// </summary>
        public static bool CambiarEstatus(int ordenId, string estatus)
        {
            string consulta = "UPDATE Ordenes SET Estatus = @estatus WHERE OrdenId = @ordenId";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@estatus", estatus);
                comando.Parameters.AddWithValue("@ordenId", ordenId);
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// pone los parametros que usan el insert y el update
        /// </summary>
        private static void AgregarParametros(SqlCommand comando, Orden orden)
        {
            comando.Parameters.AddWithValue("@clienteId", orden.ClienteId);
            comando.Parameters.AddWithValue("@equipoId", orden.EquipoId);
            comando.Parameters.AddWithValue("@tecnicoId", orden.TecnicoId);
            comando.Parameters.AddWithValue("@fechaInicio", orden.FechaInicio);
            comando.Parameters.AddWithValue("@fechaFin", orden.FechaFin);
            comando.Parameters.AddWithValue("@tipoServicio", orden.TipoServicio);
            comando.Parameters.AddWithValue("@diagnostico", orden.Diagnostico);
            comando.Parameters.AddWithValue("@estatus", orden.Estatus);
            comando.Parameters.AddWithValue("@subtotal", orden.Subtotal);
            comando.Parameters.AddWithValue("@impuesto", orden.Impuesto);
            comando.Parameters.AddWithValue("@total", orden.Total);
        }

        /// <summary>
        /// convierte la fila del lector en una Orden
        /// </summary>
        private static Orden LeerOrden(SqlDataReader lector)
        {
            Orden orden = new Orden();
            orden.OrdenId = lector.GetInt32(0);
            orden.ClienteId = lector.GetInt32(1);
            orden.NombreCliente = lector.GetString(2);
            orden.EquipoId = lector.GetInt32(3);
            orden.TecnicoId = lector.GetInt32(4);
            orden.NombreTecnico = lector.GetString(5);
            orden.FechaInicio = lector.GetDateTime(6);
            orden.FechaFin = lector.GetDateTime(7);
            orden.TipoServicio = lector.GetString(8);
            // el diagnostico puede venir vacio (NULL)
            orden.Diagnostico = lector.IsDBNull(9) ? "" : lector.GetString(9);
            orden.Estatus = lector.GetString(10);
            orden.Subtotal = lector.GetDecimal(11);
            orden.Impuesto = lector.GetDecimal(12);
            orden.Total = lector.GetDecimal(13);
            return orden;
        }
    }
}
