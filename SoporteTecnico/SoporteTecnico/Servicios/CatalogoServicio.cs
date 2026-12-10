using System;
using System.Collections.Generic;
using System.Text;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// clase con las reglas de negocio del catalogo
    /// </summary>
    public static class CatalogoServicio
    {
        /// <summary>
        /// revisa que los datos del articulo esten bien antes de guardarlo
        /// </summary>
        /// <param name="articulo">articulo a revisar</param>
        /// <returns>el mensaje de error o un texto vacio si todo esta bien</returns>
        public static string Validar(ArticuloCatalogo articulo)
        {
            if (string.IsNullOrWhiteSpace(articulo.Codigo))
            {
                return "El codigo es obligatorio";
            }

            if (string.IsNullOrWhiteSpace(articulo.Nombre))
            {
                return "El nombre es obligatorio";
            }

            if (articulo.Precio < 0)
            {
                return "El precio no puede ser negativo";
            }

            return "";
        }

        /// <summary>
        /// filtra la lista del catalogo por codigo o nombre
        /// se hace en memoria con la lista que ya se cargo para no ir a la base cada vez
        /// </summary>
        /// <param name="articulos">lista completa del catalogo</param>
        /// <param name="texto">texto que escribio el usuario</param>
        /// <returns>lista solo con los articulos que coinciden</returns>
        public static List<ArticuloCatalogo> Filtrar(List<ArticuloCatalogo> articulos, string texto)
        {
            List<ArticuloCatalogo> resultado = new List<ArticuloCatalogo>();
            foreach (ArticuloCatalogo articulo in articulos)
            {
                // se compara sin importar mayusculas o minusculas
                if (articulo.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    articulo.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase))
                {
                    resultado.Add(articulo);
                }
            }
            return resultado;
        }
    }
}
