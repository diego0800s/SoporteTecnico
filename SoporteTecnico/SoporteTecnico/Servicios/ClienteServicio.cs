using System;
using System.Collections.Generic;
using System.Text;
using SoporteTecnico.Modelos;

namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// clase con las reglas de negocio de los clientes
    /// aqui van las validaciones para no tenerlas dentro del formulario
    /// </summary>
    public static class ClienteServicio
    {
        /// <summary>
        /// revisa que los datos del cliente esten bien antes de guardarlo
        /// </summary>
        /// <param name="cliente">cliente a revisar</param>
        /// <returns>el mensaje de error o un texto vacio si todo esta bien</returns>
        public static string Validar(Cliente cliente)
        {
            // el nombre no puede ir vacio
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                return "El nombre es obligatorio";
            }

            // el telefono debe tener 10 numeros
            if (cliente.Telefono.Length != 10 || !cliente.Telefono.All(char.IsDigit))
            {
                return "El telefono debe tener 10 numeros";
            }

            return "";
        }
    }
}
