using System;
using System.Collections.Generic;
using System.Text;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// reglas de negocio de las ordenes: calculo, validacion y agenda
    /// </summary>
    public static class OrdenServicio
    {
        /// <summary>
        /// tipos de servicio que existen
        /// </summary>
        public static readonly string[] Tipos = { "Estandar", "Express", "Garantia" };

        /// <summary>
        /// estatus que puede tener una orden
        /// </summary>
        public static readonly string[] Estatus = { "Pendiente", "En Proceso", "Finalizada", "Cancelada" };

        /// <summary>
        /// crea el objeto del tipo de servicio segun el texto
        /// </summary>
        public static TipoServicio CrearTipoServicio(string tipo)
        {
            if (tipo == "Express")
            {
                TimeSpan apertura = TimeSpan.Parse(ConfiguracionServicio.Actual.HoraApertura);
                TimeSpan cierre = TimeSpan.Parse(ConfiguracionServicio.Actual.HoraCierre);
                return new ServicioExpress(apertura, cierre);
            }
            if (tipo == "Garantia")
            {
                return new ServicioGarantia();
            }
            return new ServicioEstandar();
        }

        /// <summary>
        /// calcula subtotal impuesto y total de la orden
        /// </summary>
        public static TotalesOrden CalcularTotales(TipoServicio tipoServicio, List<DetalleOrden> detalles,
            bool esMiembro, DateTime fechaInicio, decimal tasaImpuesto)
        {
            decimal subtotalBase = 0;
            int totalPiezas = 0;
            foreach (DetalleOrden detalle in detalles)
            {
                subtotalBase = subtotalBase + detalle.Importe;
                totalPiezas = totalPiezas + detalle.Cantidad;
            }

            // aqui es donde entra el polimorfismo, cada tipo calcula a su manera
            decimal subtotal = tipoServicio.CalcularSubtotal(subtotalBase, totalPiezas, esMiembro, fechaInicio);
            subtotal = Math.Round(subtotal, 2);
            decimal impuesto = Math.Round(subtotal * tasaImpuesto, 2);

            return new TotalesOrden(subtotal, impuesto, subtotal + impuesto);
        }

        /// <summary>
        /// revisa que la orden tenga lo necesario
        /// </summary>
        /// <returns>mensaje de error o vacio si esta bien</returns>
        public static string Validar(Orden orden)
        {
            if (orden.ClienteId <= 0)
            {
                return "Selecciona un cliente";
            }
            if (orden.EquipoId <= 0)
            {
                return "Selecciona un equipo";
            }
            if (orden.TecnicoId <= 0)
            {
                return "Selecciona un tecnico";
            }
            if (orden.FechaFin <= orden.FechaInicio)
            {
                return "La hora de fin debe ser mayor a la de inicio";
            }
            return "";
        }

        /// <summary>
        /// busca si la cita nueva choca con otra del mismo tecnico
        /// </summary>
        /// <param name="ordenesDelDia">ordenes del tecnico en ese dia</param>
        /// <param name="nueva">orden que se quiere guardar</param>
        /// <returns>la orden con la que choca o null si no choca</returns>
        public static Orden? BuscarChoque(List<Orden> ordenesDelDia, Orden nueva)
        {
            foreach (Orden existente in ordenesDelDia)
            {
                // no se compara con ella misma ni con las canceladas
                if (existente.OrdenId == nueva.OrdenId || existente.Estatus == "Cancelada")
                {
                    continue;
                }

                // dos horarios se enciman si uno empieza antes de que el otro termine
                if (nueva.FechaInicio < existente.FechaFin && nueva.FechaFin > existente.FechaInicio)
                {
                    return existente;
                }
            }
            return null;
        }
    }
}
