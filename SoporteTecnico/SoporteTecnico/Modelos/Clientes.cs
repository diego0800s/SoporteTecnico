using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// clase que representa un cliente del centro de soporte
    /// tiene los mismos datos que la tabla Clientes de la base de datos
    /// </summary>
    public class Cliente
    {
        /// <summary>
        /// numero del cliente, lo pone solo la base de datos (IDENTITY)
        /// </summary>
        public int ClienteId { get; set; }

        /// <summary>
        /// nombre completo del cliente
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// telefono del cliente
        /// </summary>
        public string Telefono { get; set; }

        /// <summary>
        /// 1 si el cliente tiene membresia y 0 si no tiene
        /// </summary>
        public int EsMiembro { get; set; }

        /// <summary>
        /// 1 si el cliente esta activo y 0 si se dio de baja
        /// </summary>
        public int Activo { get; set; }

        /// <summary>
        /// constructor que llena todos los datos del cliente
        /// </summary>
        /// <param name="clienteId">numero del cliente, se manda 0 si es nuevo</param>
        /// <param name="nombre">nombre completo</param>
        /// <param name="telefono">telefono</param>
        /// <param name="esMiembro">1 si tiene membresia y 0 si no</param>
        /// <param name="activo">1 si esta activo y 0 si no</param>
        public Cliente(int clienteId, string nombre, string telefono, int esMiembro, int activo)
        {
            ClienteId = clienteId;
            Nombre = nombre;
            Telefono = telefono;
            EsMiembro = esMiembro;
            Activo = activo;
        }
    }
}
