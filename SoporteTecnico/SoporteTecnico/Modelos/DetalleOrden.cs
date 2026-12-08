using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// servicio o refaccion que se aplico en una orden
    /// </summary>
    public class DetalleOrden
    {
        /// <summary>
        /// codigo del catalogo
        /// </summary>
        public string Codigo { get; set; }

        /// <summary>
        /// nombre del articulo para mostrarlo
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// cuantas piezas o veces
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// precio de una pieza
        /// </summary>
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        /// cantidad por precio
        /// </summary>
        public decimal Importe
        {
            get { return Cantidad * PrecioUnitario; }
        }

        /// <summary>
        /// constructor con todos los datos
        /// </summary>
        public DetalleOrden(string codigo, string nombre, int cantidad, decimal precioUnitario)
        {
            Codigo = codigo;
            Nombre = nombre;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }
    }
}
