using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// clase que representa los datos del archivo appsettings.json
    /// cada propiedad tiene el mismo nombre que en el json para que se lea directo
    /// </summary>
    public class Configuracion
    {
        /// <summary>
        /// nombre del negocio que se muestra en el titulo de las ventanas
        /// </summary>
        public string NombreNegocio { get; set; } = "";

        /// <summary>
        /// tasa de impuesto que se aplica a las ordenes ej 0.16 es el 16
        /// </summary>
        public decimal TasaImpuesto { get; set; }

        /// <summary>
        /// hora en que abre el negocio en formato HH:mm ej 09:00
        /// </summary>
        public string HoraApertura { get; set; } = "";

        /// <summary>
        /// hora en que cierra el negocio en formato HH:mm ej 18:00
        /// </summary>
        public string HoraCierre { get; set; } = "";

        /// <summary>
        /// moneda que se usa en los precios ej MXN
        /// </summary>
        public string Moneda { get; set; } = "";

        /// <summary>
        /// idioma con el que abre el programa es para espanol y en para ingles
        /// </summary>
        public string Idioma { get; set; } = "";

        /// <summary>
        /// cadena de conexion para entrar a la base de datos en SQL Server
        /// </summary>
        public string CadenaConexion { get; set; } = "";
    }
}

