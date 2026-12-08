namespace SoporteTecnico.Servicios
{
    /// <summary>
    /// maneja el idioma del programa (es o en)
    /// aqui estan los textos de los menus y pantallas en los dos idiomas
    /// </summary>
    public static class IdiomaServicio
    {
        /// <summary>
        /// idioma que se esta usando ahorita, es o en
        /// </summary>
        public static string IdiomaActual { get; private set; } = "es";

        /// <summary>
        /// evento propio que avisa a las pantallas cuando se cambia el idioma
        /// </summary>
        public static event EventHandler? IdiomaCambiado;

        // cada clave tiene dos textos: posicion 0 espanol y posicion 1 ingles
        private static readonly Dictionary<string, string[]> _textos = new Dictionary<string, string[]>
        {
            { "BtnNuevo", new string[] { "&Nuevo", "&New" } },
            { "BtnGuardar", new string[] { "&Guardar", "&Save" } },
            { "BtnSalir", new string[] { "&Salir", "E&xit" } },
            { "BtnBaja", new string[] { "&Dar de baja", "&Deactivate" } },
            { "BtnEliminar", new string[] { "&Eliminar", "&Delete" } },
            { "BtnCancelar", new string[] { "&Cancelar", "&Cancel" } },
            { "LblBuscar", new string[] { "Buscar:", "Search:" } },
            { "LblNombre", new string[] { "Nombre:", "Name:" } },
            { "LblCliente", new string[] { "Cliente:", "Customer:" } },
            { "ColNo", new string[] { "No.", "No." } },
            { "ColNombre", new string[] { "Nombre", "Name" } },
            { "ColCliente", new string[] { "Cliente", "Customer" } },
            { "ColTecnico", new string[] { "Técnico", "Technician" } },
            { "ColFecha", new string[] { "Fecha", "Date" } },
            { "ColTipo", new string[] { "Tipo", "Type" } },
            { "ColEstatus", new string[] { "Estatus", "Status" } },
            { "ColPrecio", new string[] { "Precio", "Price" } },
            { "ColCodigo", new string[] { "Código", "Code" } },
            { "MenuClientes", new string[] { "&Clientes", "&Customers" } },
            { "MenuEquipos", new string[] { "&Equipos", "&Devices" } },
            { "MenuOrdenes", new string[] { "&Órdenes", "&Orders" } },
            { "MenuCatalogo", new string[] { "C&atálogo", "C&atalog" } },
            { "MenuTablero", new string[] { "&Tablero", "&Board" } },
            { "MenuConfiguracion", new string[] { "C&onfiguración", "&Settings" } },
            { "LblIdioma", new string[] { "Idioma:", "Language:" } },
            { "TituloClientes", new string[] { "Clientes", "Customers" } },
            { "LblTelefono", new string[] { "Teléfono:", "Phone:" } },
            { "ChkEsMiembro", new string[] { "Es miembro", "Member" } },
            { "ColTelefono", new string[] { "Teléfono", "Phone" } },
            { "ColMiembro", new string[] { "Miembro", "Member" } },
            { "TituloEquipos", new string[] { "Equipos", "Devices" } },
            { "LblTipo", new string[] { "Tipo:", "Type:" } },
            { "LblMarca", new string[] { "Marca:", "Brand:" } },
            { "LblModelo", new string[] { "Modelo:", "Model:" } },
            { "ColMarca", new string[] { "Marca", "Brand" } },
            { "ColModelo", new string[] { "Modelo", "Model" } },
            { "TituloCatalogo", new string[] { "Catálogo de servicios y refacciones", "Services and parts catalog" } },
            { "LblCodigo", new string[] { "Código:", "Code:" } },
            { "LblPrecio", new string[] { "Precio:", "Price:" } },
            { "BtnImportar", new string[] { "&Importar CSV", "&Import CSV" } },
            { "TituloImportar", new string[] { "Importar catálogo desde CSV", "Import catalog from CSV" } },
            { "LblArchivo", new string[] { "Archivo:", "File:" } },
            { "BtnSeleccionar", new string[] { "&Seleccionar...", "&Browse..." } },
            { "LblVistaPrevia", new string[] { "Vista previa (lo que se va a guardar):", "Preview (what will be saved):" } },
            { "LblErrores", new string[] { "Bitácora de errores por línea:", "Error log by line:" } },
            { "ResumenInicial", new string[] { "Selecciona un archivo CSV", "Select a CSV file" } },
            { "ResumenImportacion", new string[] { "{0} artículos listos, {1} avisos", "{0} items ready, {1} warnings" } },
            { "BtnSincronizar", new string[] { "&Guardar en la base", "&Save to database" } },
            { "TituloOrdenes", new string[] { "Órdenes de servicio", "Service orders" } },
            { "LblOrdenes", new string[] { "Órdenes:", "Orders:" } },
            { "LblEquipo", new string[] { "Equipo:", "Device:" } },
            { "LblTecnico", new string[] { "Técnico:", "Technician:" } },
            { "LblFecha", new string[] { "Fecha:", "Date:" } },
            { "LblHoraInicio", new string[] { "Hora inicio:", "Start time:" } },
            { "LblHoraFin", new string[] { "Hora fin:", "End time:" } },
            { "LblTipoServicio", new string[] { "Tipo de servicio:", "Service type:" } },
            { "LblEstatus", new string[] { "Estatus:", "Status:" } },
            { "LblDiagnostico", new string[] { "Diagnóstico:", "Diagnosis:" } },
            { "LblArticulo", new string[] { "Servicio o refacción:", "Service or part:" } },
            { "LblCantidad", new string[] { "Cantidad:", "Quantity:" } },
            { "BtnAgregar", new string[] { "&Agregar", "&Add" } },
            { "BtnQuitar", new string[] { "&Quitar", "&Remove" } },
            { "BtnExportar", new string[] { "&Exportar CSV", "&Export CSV" } },
            { "ColServicio", new string[] { "Servicio / refacción", "Service / part" } },
            { "ColCantidad", new string[] { "Cant.", "Qty" } },
            { "ColImporte", new string[] { "Importe", "Amount" } },
            { "Subtotal", new string[] { "Subtotal: ", "Subtotal: " } },
            { "Iva", new string[] { "IVA: ", "VAT: " } },
            { "Total", new string[] { "Total: ", "Total: " } },
            { "TituloTablero", new string[] { "Tablero de órdenes activas", "Active orders board" } },
            { "LblLeyenda", new string[] { "Rojo: Express (urgente)    Amarillo: Pendiente    Azul: En Proceso", "Red: Express (urgent)    Yellow: Pending    Blue: In progress" } },
            { "LblTituloDetalle", new string[] { "Detalle de la orden", "Order details" } },
            { "DetOrden", new string[] { "Orden: ", "Order: " } },
            { "DetCliente", new string[] { "Cliente: ", "Customer: " } },
            { "DetTecnico", new string[] { "Técnico: ", "Technician: " } },
            { "DetFecha", new string[] { "Fecha: ", "Date: " } },
            { "DetTipo", new string[] { "Tipo: ", "Type: " } },
            { "DetEstatus", new string[] { "Estatus: ", "Status: " } },
            { "DetDiagnostico", new string[] { "Diagnóstico: ", "Diagnosis: " } },
            { "DetServicios", new string[] { "Servicios:", "Services:" } },
            { "DetA", new string[] { " a ", " to " } },
            { "BtnCambiarEstatus", new string[] { "&Cambiar estatus", "&Change status" } },
            { "BtnActualizar", new string[] { "&Actualizar", "&Refresh" } },
            { "TituloConfiguracion", new string[] { "Configuración", "Settings" } },
            { "LblNombreNegocio", new string[] { "Nombre del negocio:", "Business name:" } },
            { "LblTasa", new string[] { "Impuesto (%):", "Tax (%):" } },
            { "LblHoraApertura", new string[] { "Hora de apertura:", "Opening time:" } },
            { "LblHoraCierre", new string[] { "Hora de cierre:", "Closing time:" } },
            { "LblMoneda", new string[] { "Moneda:", "Currency:" } },
            { "LblIdiomaDefecto", new string[] { "Idioma por defecto:", "Default language:" } },
            { "LblCadenaConexion", new string[] { "Cadena de conexión a SQL Server:", "SQL Server connection string:" } },
        };

        /// <summary>
        /// cambia el idioma y lanza el evento para que las pantallas se actualicen
        /// </summary>
        /// <param name="idioma">es o en</param>
        public static void CambiarIdioma(string idioma)
        {
            IdiomaActual = idioma == "en" ? "en" : "es";
            IdiomaCambiado?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// regresa el texto de la clave en el idioma actual
        /// si la clave no existe regresa la misma clave para que se note
        /// </summary>
        public static string Texto(string clave)
        {
            if (!_textos.ContainsKey(clave))
            {
                return clave;
            }
            return IdiomaActual == "en" ? _textos[clave][1] : _textos[clave][0];
        }
    }
}
