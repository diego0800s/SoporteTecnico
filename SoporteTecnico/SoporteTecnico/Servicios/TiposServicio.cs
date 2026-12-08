using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// clase base de los tipos de servicio, cada hijo calcula su precio diferente
    /// </summary>
    public abstract class TipoServicio
    {
        /// <summary>
        /// calcula el subtotal con las reglas de cada tipo
        /// </summary>
        /// <param name="subtotalBase">suma de cantidad por precio</param>
        /// <param name="totalPiezas">suma de las cantidades</param>
        /// <param name="esMiembro">si el cliente tiene membresia</param>
        /// <param name="fechaInicio">fecha y hora de la cita</param>
        public abstract decimal CalcularSubtotal(decimal subtotalBase, int totalPiezas, bool esMiembro, DateTime fechaInicio);

        /// <summary>
        /// aplica los descuentos por piezas y por membresia
        /// </summary>
        protected decimal AplicarDescuentos(decimal monto, int totalPiezas, bool esMiembro)
        {
            decimal porcentaje = 0;

            // descuento escalonado
            if (totalPiezas >= 5)
            {
                porcentaje = 0.10m;
            }
            else if (totalPiezas >= 3)
            {
                porcentaje = 0.05m;
            }

            if (esMiembro)
            {
                porcentaje = porcentaje + 0.10m;
            }

            return monto - (monto * porcentaje);
        }
    }

    /// <summary>
    /// servicio normal, solo descuentos
    /// </summary>
    public class ServicioEstandar : TipoServicio
    {
        /// <summary>
        /// subtotal menos descuentos
        /// </summary>
        public override decimal CalcularSubtotal(decimal subtotalBase, int totalPiezas, bool esMiembro, DateTime fechaInicio)
        {
            return AplicarDescuentos(subtotalBase, totalPiezas, esMiembro);
        }
    }

    /// <summary>
    /// servicio urgente, lleva recargo y mas si es fuera de horario
    /// </summary>
    public class ServicioExpress : TipoServicio
    {
        private TimeSpan _horaApertura;
        private TimeSpan _horaCierre;

        /// <summary>
        /// recibe el horario del negocio para saber si es fuera de horario
        /// </summary>
        public ServicioExpress(TimeSpan horaApertura, TimeSpan horaCierre)
        {
            _horaApertura = horaApertura;
            _horaCierre = horaCierre;
        }

        /// <summary>
        /// 30 por ciento de recargo, 20 mas fuera de horario y luego descuentos
        /// </summary>
        public override decimal CalcularSubtotal(decimal subtotalBase, int totalPiezas, bool esMiembro, DateTime fechaInicio)
        {
            decimal monto = subtotalBase * 1.30m;

            TimeSpan hora = fechaInicio.TimeOfDay;
            if (hora < _horaApertura || hora >= _horaCierre)
            {
                monto = monto * 1.20m;
            }

            return AplicarDescuentos(monto, totalPiezas, esMiembro);
        }
    }

    /// <summary>
    /// servicio por garantia, se cobra la mitad
    /// </summary>
    public class ServicioGarantia : TipoServicio
    {
        /// <summary>
        /// solo el 50 por ciento, sin descuentos
        /// </summary>
        public override decimal CalcularSubtotal(decimal subtotalBase, int totalPiezas, bool esMiembro, DateTime fechaInicio)
        {
            return subtotalBase * 0.50m;
        }
    }
}
