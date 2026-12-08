using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// representa un servicio o refaccion del catalogo ej Limpieza interna o Disco SSD
    /// es un record, una forma corta de hacer una clase que solo guarda datos
    /// el compilador crea solo las propiedades Codigo Nombre y Precio y el constructor
    /// </summary>
    /// <param name="Codigo">codigo unico del articulo ej LIMPIEZA</param>
    /// <param name="Nombre">nombre que se muestra ej Limpieza interna</param>
    /// <param name="Precio">precio sin impuestos</param>
    public record ArticuloCatalogo(string Codigo, string Nombre, decimal Precio);
}
