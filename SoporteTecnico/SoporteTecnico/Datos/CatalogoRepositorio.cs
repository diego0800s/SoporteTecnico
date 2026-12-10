using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Datos
{
    /// <summary>
    /// clase que se encarga de todo lo de la tabla Catalogo en SQL Server
    /// todas las consultas usan parametros para evitar inyeccion SQL
    /// </summary>
    public static class CatalogoRepositorio
    {
        /// <summary>
        /// obtiene todos los articulos del catalogo ordenados por nombre
        /// </summary>
        /// <returns>lista con los articulos</returns>
        public static List<ArticuloCatalogo> ObtenerCatalogo()
        {
            List<ArticuloCatalogo> articulos = new List<ArticuloCatalogo>();
            string consulta = "SELECT Codigo, Nombre, Precio FROM Catalogo ORDER BY Nombre";

            // el using cierra la conexion solo aunque haya un error
            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        string codigo = lector.GetString(0);
                        string nombre = lector.GetString(1);
                        decimal precio = lector.GetDecimal(2);
                        articulos.Add(new ArticuloCatalogo(codigo, nombre, precio));
                    }
                }
            }
            return articulos;
        }

        /// <summary>
        /// revisa si ya existe un articulo con ese codigo
        /// </summary>
        /// <param name="codigo">codigo a buscar</param>
        /// <returns>true si ya existe</returns>
        public static bool ExisteCodigo(string codigo)
        {
            string consulta = "SELECT COUNT(*) FROM Catalogo WHERE Codigo = @codigo";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@codigo", codigo);
                conexion.Open();
                int cantidad = (int)comando.ExecuteScalar();
                return cantidad > 0;
            }
        }

        /// <summary>
        /// agrega un articulo nuevo al catalogo
        /// </summary>
        /// <param name="articulo">articulo a guardar</param>
        /// <returns>true si se guardo</returns>
        public static bool AgregarArticulo(ArticuloCatalogo articulo)
        {
            string consulta = "INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES (@codigo, @nombre, @precio)";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@codigo", articulo.Codigo);
                comando.Parameters.AddWithValue("@nombre", articulo.Nombre);
                comando.Parameters.AddWithValue("@precio", articulo.Precio);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// actualiza el nombre y precio de un articulo, el codigo no se cambia
        /// </summary>
        /// <param name="articulo">articulo con los datos nuevos</param>
        /// <returns>true si se actualizo</returns>
        public static bool ActualizarArticulo(ArticuloCatalogo articulo)
        {
            string consulta = "UPDATE Catalogo SET Nombre = @nombre, Precio = @precio WHERE Codigo = @codigo";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@nombre", articulo.Nombre);
                comando.Parameters.AddWithValue("@precio", articulo.Precio);
                comando.Parameters.AddWithValue("@codigo", articulo.Codigo);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// borra un articulo del catalogo (baja fisica)
        /// si el articulo ya se uso en alguna orden SQL Server no deja borrarlo por la llave foranea
        /// </summary>
        /// <param name="codigo">codigo del articulo a borrar</param>
        /// <returns>true si se borro</returns>
        public static bool EliminarArticulo(string codigo)
        {
            string consulta = "DELETE FROM Catalogo WHERE Codigo = @codigo";

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@codigo", codigo);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        /// <summary>
        /// guarda los articulos del csv en una transaccion
        /// si el codigo ya existe actualiza nombre y precio, si no lo inserta
        /// </summary>
        public static void SincronizarCatalogo(List<ArticuloCatalogo> articulos, out int insertados, out int actualizados)
        {
            insertados = 0;
            actualizados = 0;

            using (SqlConnection conexion = new SqlConnection(ConfiguracionServicio.Actual.CadenaConexion))
            {
                conexion.Open();
                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        foreach (ArticuloCatalogo articulo in articulos)
                        {
                            // primero se intenta actualizar, si no cambio ninguna fila es que no existe
                            string actualizar = "UPDATE Catalogo SET Nombre = @nombre, Precio = @precio WHERE Codigo = @codigo";
                            using (SqlCommand comando = new SqlCommand(actualizar, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@nombre", articulo.Nombre);
                                comando.Parameters.AddWithValue("@precio", articulo.Precio);
                                comando.Parameters.AddWithValue("@codigo", articulo.Codigo);
                                if (comando.ExecuteNonQuery() > 0)
                                {
                                    actualizados++;
                                    continue;
                                }
                            }

                            string insertar = "INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES (@codigo, @nombre, @precio)";
                            using (SqlCommand comando = new SqlCommand(insertar, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@codigo", articulo.Codigo);
                                comando.Parameters.AddWithValue("@nombre", articulo.Nombre);
                                comando.Parameters.AddWithValue("@precio", articulo.Precio);
                                comando.ExecuteNonQuery();
                                insertados++;
                            }
                        }
                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
