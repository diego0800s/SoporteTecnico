using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// resultado del calculo de una orden
    /// </summary>
    public record TotalesOrden(decimal Subtotal, decimal Impuesto, decimal Total);
}
