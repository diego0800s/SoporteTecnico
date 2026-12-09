using SoporteTecnico.Datos;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// pantalla para crear y modificar ordenes de servicio
    /// </summary>
    public partial class FormularioOrdenes : Form
    {
        // 0 es orden nueva
        private int _ordenIdSeleccionado = 0;

        // servicios y refacciones de la orden que se esta capturando
        private List<DetalleOrden> _detalles = new List<DetalleOrden>();

        /// <summary>
        /// constructor
        /// </summary>
        public FormularioOrdenes()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloOrdenes");
            lblOrdenes.Text = IdiomaServicio.Texto("LblOrdenes");
            lblCliente.Text = IdiomaServicio.Texto("LblCliente");
            lblEquipo.Text = IdiomaServicio.Texto("LblEquipo");
            lblTecnico.Text = IdiomaServicio.Texto("LblTecnico");
            lblFecha.Text = IdiomaServicio.Texto("LblFecha");
            lblHoraInicio.Text = IdiomaServicio.Texto("LblHoraInicio");
            lblHoraFin.Text = IdiomaServicio.Texto("LblHoraFin");
            lblTipoServicio.Text = IdiomaServicio.Texto("LblTipoServicio");
            lblEstatus.Text = IdiomaServicio.Texto("LblEstatus");
            lblDiagnostico.Text = IdiomaServicio.Texto("LblDiagnostico");
            lblArticulo.Text = IdiomaServicio.Texto("LblArticulo");
            lblCantidad.Text = IdiomaServicio.Texto("LblCantidad");
            btnAgregar.Text = IdiomaServicio.Texto("BtnAgregar");
            btnQuitar.Text = IdiomaServicio.Texto("BtnQuitar");
            btnNuevo.Text = IdiomaServicio.Texto("BtnNuevo");
            btnGuardar.Text = IdiomaServicio.Texto("BtnGuardar");
            btnExportar.Text = IdiomaServicio.Texto("BtnExportar");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
        }

        /// <summary>
        /// llena las listas y carga las ordenes
        /// </summary>
        private void FormularioOrdenes_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            try
            {
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "ClienteId";
                cmbCliente.DataSource = ClienteRepositorio.ObtenerClientes();

                cmbTecnico.DisplayMember = "Nombre";
                cmbTecnico.ValueMember = "TecnicoId";
                cmbTecnico.DataSource = TecnicoRepositorio.ObtenerTecnicos();

                cmbArticulo.DisplayMember = "Nombre";
                cmbArticulo.ValueMember = "Codigo";
                cmbArticulo.DataSource = CatalogoRepositorio.ObtenerCatalogo();

                cmbTipoServicio.Items.AddRange(OrdenServicio.Tipos);
                cmbEstatus.Items.AddRange(OrdenServicio.Estatus);

                CargarOrdenes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// muestra las ordenes en la tabla de la izquierda
        /// </summary>
        private void CargarOrdenes()
        {
            dgvOrdenes.DataSource = OrdenRepositorio.ObtenerOrdenes();

            foreach (DataGridViewColumn columna in dgvOrdenes.Columns)
            {
                columna.Visible = false;
            }
            dgvOrdenes.Columns["OrdenId"].Visible = true;
            dgvOrdenes.Columns["OrdenId"].HeaderText = IdiomaServicio.Texto("ColNo");
            dgvOrdenes.Columns["NombreCliente"].Visible = true;
            dgvOrdenes.Columns["NombreCliente"].HeaderText = IdiomaServicio.Texto("ColCliente");
            dgvOrdenes.Columns["FechaInicio"].Visible = true;
            dgvOrdenes.Columns["FechaInicio"].HeaderText = IdiomaServicio.Texto("ColFecha");
            dgvOrdenes.Columns["FechaInicio"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvOrdenes.Columns["Estatus"].Visible = true;
            dgvOrdenes.Columns["Estatus"].HeaderText = IdiomaServicio.Texto("ColEstatus");
            dgvOrdenes.Columns["Total"].Visible = true;
            dgvOrdenes.Columns["Total"].DefaultCellStyle.Format = "C2";
        }

        /// <summary>
        /// muestra los detalles en la tabla de servicios
        /// </summary>
        private void MostrarDetalles()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = _detalles;
            dgvDetalle.Columns["Codigo"].Visible = false;
            dgvDetalle.Columns["Nombre"].HeaderText = IdiomaServicio.Texto("ColServicio");
            dgvDetalle.Columns["Cantidad"].HeaderText = IdiomaServicio.Texto("ColCantidad");
            dgvDetalle.Columns["PrecioUnitario"].HeaderText = IdiomaServicio.Texto("ColPrecio");
            dgvDetalle.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns["Importe"].HeaderText = IdiomaServicio.Texto("ColImporte");
            dgvDetalle.Columns["Importe"].DefaultCellStyle.Format = "C2";
        }

        /// <summary>
        /// deja todo listo para una orden nueva
        /// </summary>
        private void LimpiarCampos()
        {
            _ordenIdSeleccionado = 0;
            cmbCliente.SelectedIndex = -1;
            cmbEquipo.DataSource = null;
            cmbTecnico.SelectedIndex = -1;

            // la cita empieza a la hora de apertura y dura una hora
            DateTime inicio = DateTime.Today.Add(TimeSpan.Parse(ConfiguracionServicio.Actual.HoraApertura));
            dtpFecha.Value = DateTime.Today;
            dtpHoraInicio.Value = inicio;
            dtpHoraFin.Value = inicio.AddHours(1);

            cmbTipoServicio.SelectedItem = "Estandar";
            cmbEstatus.SelectedItem = "Pendiente";
            txtDiagnostico.Clear();
            _detalles = new List<DetalleOrden>();
            MostrarDetalles();
            ActualizarTotales();
            dgvOrdenes.ClearSelection();
        }

        /// <summary>
        /// junta la fecha con la hora de los dos controles
        /// </summary>
        private DateTime UnirFechaHora(DateTimePicker hora)
        {
            return dtpFecha.Value.Date + hora.Value.TimeOfDay;
        }

        /// <summary>
        /// calcula y muestra subtotal iva y total
        /// </summary>
        private TotalesOrden ActualizarTotales()
        {
            string tipo = cmbTipoServicio.SelectedItem == null ? "Estandar" : cmbTipoServicio.SelectedItem.ToString()!;
            Cliente? cliente = cmbCliente.SelectedItem as Cliente;
            bool esMiembro = cliente != null && cliente.EsMiembro == 1;

            TipoServicio tipoServicio = OrdenServicio.CrearTipoServicio(tipo);
            TotalesOrden totales = OrdenServicio.CalcularTotales(tipoServicio, _detalles, esMiembro,
                UnirFechaHora(dtpHoraInicio), ConfiguracionServicio.Actual.TasaImpuesto);

            lblSubtotal.Text = IdiomaServicio.Texto("Subtotal") + totales.Subtotal.ToString("C2");
            lblImpuesto.Text = IdiomaServicio.Texto("Iva") + totales.Impuesto.ToString("C2");
            lblTotal.Text = IdiomaServicio.Texto("Total") + totales.Total.ToString("C2");
            return totales;
        }

        /// <summary>
        /// al cambiar de cliente se cargan sus equipos
        /// </summary>
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cliente? cliente = cmbCliente.SelectedItem as Cliente;
            if (cliente == null)
            {
                cmbEquipo.DataSource = null;
            }
            else
            {
                cmbEquipo.ValueMember = "EquipoId";
                cmbEquipo.DataSource = EquipoRepositorio.ObtenerEquiposPorCliente(cliente.ClienteId);
            }
            ActualizarTotales();
        }

        /// <summary>
        /// recalcula cuando cambia el tipo de servicio
        /// </summary>
        private void cmbTipoServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotales();
        }

        /// <summary>
        /// recalcula cuando cambia la fecha o la hora
        /// </summary>
        private void dtpFechaHora_ValueChanged(object sender, EventArgs e)
        {
            ActualizarTotales();
        }

        /// <summary>
        /// al seleccionar una orden se pasan sus datos a los campos
        /// </summary>
        private void dgvOrdenes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrdenes.CurrentRow == null || !dgvOrdenes.CurrentRow.Selected)
            {
                return;
            }

            Orden orden = (Orden)dgvOrdenes.CurrentRow.DataBoundItem;
            _ordenIdSeleccionado = orden.OrdenId;
            cmbCliente.SelectedValue = orden.ClienteId;
            cmbEquipo.SelectedValue = orden.EquipoId;
            cmbTecnico.SelectedValue = orden.TecnicoId;
            dtpFecha.Value = orden.FechaInicio.Date;
            dtpHoraInicio.Value = orden.FechaInicio;
            dtpHoraFin.Value = orden.FechaFin;
            cmbTipoServicio.SelectedItem = orden.TipoServicio;
            cmbEstatus.SelectedItem = orden.Estatus;
            txtDiagnostico.Text = orden.Diagnostico;

            _detalles = OrdenRepositorio.ObtenerDetalles(orden.OrdenId);
            MostrarDetalles();
            ActualizarTotales();
        }

        /// <summary>
        /// agrega el servicio o refaccion elegido a la orden
        /// </summary>
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ArticuloCatalogo? articulo = cmbArticulo.SelectedItem as ArticuloCatalogo;
            if (articulo == null)
            {
                MessageBox.Show("Selecciona un servicio o refaccion", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)nudCantidad.Value;

            // si ya estaba en la lista solo se suma la cantidad
            bool encontrado = false;
            foreach (DetalleOrden detalle in _detalles)
            {
                if (detalle.Codigo == articulo.Codigo)
                {
                    detalle.Cantidad = detalle.Cantidad + cantidad;
                    encontrado = true;
                }
            }
            if (!encontrado)
            {
                _detalles.Add(new DetalleOrden(articulo.Codigo, articulo.Nombre, cantidad, articulo.Precio));
            }

            MostrarDetalles();
            ActualizarTotales();
        }

        /// <summary>
        /// quita de la orden el renglon seleccionado
        /// </summary>
        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                return;
            }
            _detalles.Remove((DetalleOrden)dgvDetalle.CurrentRow.DataBoundItem);
            MostrarDetalles();
            ActualizarTotales();
        }

        /// <summary>
        /// nueva orden
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// valida, revisa que no choque la cita y guarda la orden
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Orden orden = new Orden();
            orden.OrdenId = _ordenIdSeleccionado;
            orden.ClienteId = cmbCliente.SelectedValue == null ? 0 : (int)cmbCliente.SelectedValue;
            orden.EquipoId = cmbEquipo.SelectedValue == null ? 0 : (int)cmbEquipo.SelectedValue;
            orden.TecnicoId = cmbTecnico.SelectedValue == null ? 0 : (int)cmbTecnico.SelectedValue;
            orden.FechaInicio = UnirFechaHora(dtpHoraInicio);
            orden.FechaFin = UnirFechaHora(dtpHoraFin);
            orden.TipoServicio = cmbTipoServicio.SelectedItem!.ToString()!;
            orden.Estatus = cmbEstatus.SelectedItem!.ToString()!;
            orden.Diagnostico = txtDiagnostico.Text.Trim();

            string error = OrdenServicio.Validar(orden);
            if (error != "")
            {
                MessageBox.Show(error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // revisar que el tecnico no tenga otra cita a esa hora
                if (orden.Estatus != "Cancelada")
                {
                    List<Orden> ordenesDelDia = OrdenRepositorio.ObtenerOrdenesDeTecnicoPorDia(orden.TecnicoId, orden.FechaInicio);
                    Orden? choque = OrdenServicio.BuscarChoque(ordenesDelDia, orden);
                    if (choque != null)
                    {
                        MessageBox.Show("El tecnico ya tiene la orden " + choque.OrdenId + " de " +
                            choque.FechaInicio.ToString("HH:mm") + " a " + choque.FechaFin.ToString("HH:mm"),
                            "Horario ocupado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                TotalesOrden totales = ActualizarTotales();
                orden.Subtotal = totales.Subtotal;
                orden.Impuesto = totales.Impuesto;
                orden.Total = totales.Total;

                int ordenId = OrdenRepositorio.GuardarOrden(orden, _detalles);
                MessageBox.Show("Orden " + ordenId + " guardada correctamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarOrdenes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// exporta a csv el reporte de ordenes finalizadas
        /// </summary>
        private void btnExportar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivos CSV (*.csv)|*.csv";
                dialogo.FileName = "ordenes_finalizadas_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                if (dialogo.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    int cantidad = CsvServicio.ExportarOrdenesFinalizadas(OrdenRepositorio.ObtenerOrdenes(), dialogo.FileName);
                    MessageBox.Show("Se exportaron " + cantidad + " ordenes finalizadas", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// cierra la ventana
        /// </summary>
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
