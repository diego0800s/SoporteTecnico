using System;
using System.Collections.Generic;
using System.Text;
namespace SoporteTecnico.Modelos
{
    /// <summary>
    /// clase que representa un equipo (laptop o pc de escritorio) de un cliente
    /// tiene los mismos datos que la tabla Equipos de la base de datos
    /// </summary>
    public class Equipo
    {
        /// <summary>
        /// numero del equipo, lo pone solo la base de datos (IDENTITY)
        /// </summary>
        public int EquipoId { get; set; }

        /// <summary>
        /// numero del cliente al que le pertenece el equipo
        /// </summary>
        public int ClienteId { get; set; }

        /// <summary>
        /// tipo de equipo puede ser Laptop o Escritorio
        /// </summary>
        public string Tipo { get; set; }

        /// <summary>
        /// marca del equipo ej HP Dell Lenovo
        /// </summary>
        public string Marca { get; set; }

        /// <summary>
        /// modelo del equipo ej Pavilion 15
        /// </summary>
        public string Modelo { get; set; }

        /// <summary>
        /// 1 si el equipo esta activo y 0 si se dio de baja
        /// </summary>
        public int Activo { get; set; }

        /// <summary>
        /// constructor que llena todos los datos del equipo
        /// </summary>
        /// <param name="equipoId">numero del equipo, se manda 0 si es nuevo</param>
        /// <param name="clienteId">numero del cliente dueno del equipo</param>
        /// <param name="tipo">Laptop o Escritorio</param>
        /// <param name="marca">marca</param>
        /// <param name="modelo">modelo</param>
        /// <param name="activo">1 si esta activo y 0 si no</param>
        public Equipo(int equipoId, int clienteId, string tipo, string marca, string modelo, int activo)
        {
            EquipoId = equipoId;
            ClienteId = clienteId;
            Tipo = tipo;
            Marca = marca;
            Modelo = modelo;
            Activo = activo;
        }

        /// <summary>
        /// texto que se muestra cuando el equipo aparece en una lista ej Laptop HP Pavilion 15
        /// </summary>
        public override string ToString()
        {
            return Tipo + " " + Marca + " " + Modelo;
        }
    }
}
