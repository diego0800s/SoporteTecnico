using SoporteTecnico.Datos;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// tablero con las ordenes activas pintadas por color y su detalle a la derecha
    /// </summary>
    public partial class FormularioTablero : Form
    {
        /// <summary>
        /// constructor
        /// </summary>
        public FormularioTablero()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloTablero");
            lblLeyenda.Text = IdiomaServicio.Texto("LblLeyenda");
            lblTituloDetalle.Text = IdiomaServicio.Texto("LblTituloDetalle");
            lblDetServicios.Text = IdiomaServicio.Texto("DetServicios");
            btnCambiarEstatus.Text = IdiomaServicio.Texto("BtnCambiarEstatus");
            btnActualizar.Text = IdiomaServicio.Texto("BtnActualizar");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
        }

        /// <summary>
        /// carga las ordenes al abrir
        /// </summary>
        private void FormularioTablero_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            cmbNuevoEstatus.Items.AddRange(OrdenServicio.Estatus);
            try
            {
                CargarTablero();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// trae las ordenes activas y las pone en la tabla
        /// </summary>
        private void CargarTablero()
        {
            LimpiarDetalle();
            dgvTablero.DataSource = TableroServicio.FiltrarActivas(OrdenRepositorio.ObtenerOrdenes());

            foreach (DataGridViewColumn columna in dgvTablero.Columns)
            {
                columna.Visible = false;
            }
            dgvTablero.Columns["OrdenId"].Visible = true;
            dgvTablero.Columns["OrdenId"].HeaderText = IdiomaServicio.Texto("ColNo");
            dgvTablero.Columns["NombreCliente"].Visible = true;
            dgvTablero.Columns["NombreCliente"].HeaderText = IdiomaServicio.Texto("ColCliente");
            dgvTablero.Columns["NombreTecnico"].Visible = true;
            dgvTablero.Columns["NombreTecnico"].HeaderText = IdiomaServicio.Texto("ColTecnico");
            dgvTablero.Columns["FechaInicio"].Visible = true;
            dgvTablero.Columns["FechaInicio"].HeaderText = IdiomaServicio.Texto("ColFecha");
            dgvTablero.Columns["FechaInicio"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvTablero.Columns["TipoServicio"].Visible = true;
            dgvTablero.Columns["TipoServicio"].HeaderText = IdiomaServicio.Texto("ColTipo");
            dgvTablero.Columns["Estatus"].Visible = true;
            dgvTablero.Columns["Estatus"].HeaderText = IdiomaServicio.Texto("ColEstatus");
        }

        /// <summary>
        /// cuando la tabla termina de llenarse se pinta cada fila con su color
        /// </summary>
        private void dgvTablero_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow fila in dgvTablero.Rows)
            {
                Orden orden = (Orden)fila.DataBoundItem;
                fila.DefaultCellStyle.BackColor = TableroServicio.ObtenerColor(orden);
            }
            dgvTablero.ClearSelection();
            LimpiarDetalle();
        }

        /// <summary>
        /// al seleccionar una fila se actualiza el panel de detalle
        /// </summary>
        private void dgvTablero_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTablero.CurrentRow == null || !dgvTablero.CurrentRow.Selected)
            {
                return;
            }

            Orden orden = (Orden)dgvTablero.CurrentRow.DataBoundItem;
            lblDetOrden.Text = IdiomaServicio.Texto("DetOrden") + orden.OrdenId;
            lblDetCliente.Text = IdiomaServicio.Texto("DetCliente") + orden.NombreCliente;
            lblDetTecnico.Text = IdiomaServicio.Texto("DetTecnico") + orden.NombreTecnico;
            lblDetFecha.Text = IdiomaServicio.Texto("DetFecha") + orden.FechaInicio.ToString("dd/MM/yyyy HH:mm") +
                IdiomaServicio.Texto("DetA") + orden.FechaFin.ToString("HH:mm");
            lblDetTipo.Text = IdiomaServicio.Texto("DetTipo") + orden.TipoServicio;
            lblDetEstatus.Text = IdiomaServicio.Texto("DetEstatus") + orden.Estatus;
            lblDetDiagnostico.Text = IdiomaServicio.Texto("DetDiagnostico") + orden.Diagnostico;
            lblDetTotal.Text = IdiomaServicio.Texto("Total") + orden.Total.ToString("C2");
            cmbNuevoEstatus.SelectedItem = orden.Estatus;

            lstServicios.Items.Clear();
            foreach (DetalleOrden detalle in OrdenRepositorio.ObtenerDetalles(orden.OrdenId))
            {
                lstServicios.Items.Add(detalle.Cantidad + " x " + detalle.Nombre + "  " + detalle.Importe.ToString("C2"));
            }
        }

        /// <summary>
        /// deja el panel de detalle vacio
        /// </summary>
        private void LimpiarDetalle()
        {
            lblDetOrden.Text = IdiomaServicio.Texto("DetOrden") + "-";
            lblDetCliente.Text = IdiomaServicio.Texto("DetCliente") + "-";
            lblDetTecnico.Text = IdiomaServicio.Texto("DetTecnico") + "-";
            lblDetFecha.Text = IdiomaServicio.Texto("DetFecha") + "-";
            lblDetTipo.Text = IdiomaServicio.Texto("DetTipo") + "-";
            lblDetEstatus.Text = IdiomaServicio.Texto("DetEstatus") + "-";
            lblDetDiagnostico.Text = IdiomaServicio.Texto("DetDiagnostico") + "-";
            lblDetTotal.Text = IdiomaServicio.Texto("Total") + 0m.ToString("C2");
            lstServicios.Items.Clear();
            cmbNuevoEstatus.SelectedIndex = -1;
        }

        /// <summary>
        /// cambia el estatus de la orden seleccionada
        /// </summary>
        private void btnCambiarEstatus_Click(object sender, EventArgs e)
        {
            if (dgvTablero.CurrentRow == null || !dgvTablero.CurrentRow.Selected || cmbNuevoEstatus.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una orden y un estatus", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Orden orden = (Orden)dgvTablero.CurrentRow.DataBoundItem;
            try
            {
                OrdenRepositorio.CambiarEstatus(orden.OrdenId, cmbNuevoEstatus.SelectedItem.ToString()!);
                CargarTablero();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estatus: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// vuelve a leer las ordenes
        /// </summary>
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarTablero();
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
