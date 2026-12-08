using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// orden de servicio, igual que la tabla Ordenes
    /// </summary>
    public class Orden
    {
        /// <summary>
        /// numero de la orden
        /// </summary>
        public int OrdenId { get; set; }

        /// <summary>
        /// cliente de la orden
        /// </summary>
        public int ClienteId { get; set; }

        /// <summary>
        /// nombre del cliente, solo para mostrarlo en la tabla
        /// </summary>
        public string NombreCliente { get; set; } = "";

        /// <summary>
        /// equipo que se va a revisar
        /// </summary>
        public int EquipoId { get; set; }

        /// <summary>
        /// tecnico asignado
        /// </summary>
        public int TecnicoId { get; set; }

        /// <summary>
        /// nombre del tecnico, solo para mostrarlo en la tabla
        /// </summary>
        public string NombreTecnico { get; set; } = "";

        /// <summary>
        /// fecha y hora en que empieza la cita
        /// </summary>
        public DateTime FechaInicio { get; set; }

        /// <summary>
        /// fecha y hora en que termina la cita
        /// </summary>
        public DateTime FechaFin { get; set; }

        /// <summary>
        /// Estandar Express o Garantia
        /// </summary>
        public string TipoServicio { get; set; } = "";

        /// <summary>
        /// lo que tiene el equipo
        /// </summary>
        public string Diagnostico { get; set; } = "";

        /// <summary>
        /// Pendiente En Proceso Finalizada o Cancelada
        /// </summary>
        public string Estatus { get; set; } = "";

        /// <summary>
        /// subtotal ya con recargos y descuentos
        /// </summary>
        public decimal Subtotal { get; set; }

        /// <summary>
        /// iva
        /// </summary>
        public decimal Impuesto { get; set; }

        /// <summary>
        /// total a pagar
        /// </summary>
        public decimal Total { get; set; }
    }
}
