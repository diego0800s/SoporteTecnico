using SoporteTecnico.Datos;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// pantalla para registrar modificar y dar de baja los equipos de cada cliente
    /// primero se elige el cliente y en la tabla salen solo sus equipos
    /// </summary>
    public partial class FormularioEquipos : Form
    {
        // numero del equipo que esta seleccionado, 0 quiere decir que es un equipo nuevo
        private int _equipoIdSeleccionado = 0;

        /// <summary>
        /// constructor del formulario
        /// </summary>
        public FormularioEquipos()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloEquipos");
            lblCliente.Text = IdiomaServicio.Texto("LblCliente");
            lblTipo.Text = IdiomaServicio.Texto("LblTipo");
            lblMarca.Text = IdiomaServicio.Texto("LblMarca");
            lblModelo.Text = IdiomaServicio.Texto("LblModelo");
            btnNuevo.Text = IdiomaServicio.Texto("BtnNuevo");
            btnGuardar.Text = IdiomaServicio.Texto("BtnGuardar");
            btnBaja.Text = IdiomaServicio.Texto("BtnBaja");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
        }

        /// <summary>
        /// se ejecuta al abrir la ventana y llena la lista de clientes
        /// </summary>
        private void FormularioEquipos_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            try
            {
                // primero se dice que propiedad se muestra y cual es el valor
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "ClienteId";
                cmbCliente.DataSource = ClienteRepositorio.ObtenerClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// regresa el cliente que esta elegido en la lista o null si no hay ninguno
        /// </summary>
        private Cliente? ObtenerClienteSeleccionado()
        {
            return cmbCliente.SelectedItem as Cliente;
        }

        /// <summary>
        /// carga en la tabla los equipos del cliente elegido
        /// </summary>
        private void CargarEquipos()
        {
            Cliente? cliente = ObtenerClienteSeleccionado();
            if (cliente == null)
            {
                return;
            }

            dgvEquipos.DataSource = EquipoRepositorio.ObtenerEquiposPorCliente(cliente.ClienteId);
            dgvEquipos.Columns["EquipoId"].HeaderText = IdiomaServicio.Texto("ColNo");
            dgvEquipos.Columns["Tipo"].HeaderText = IdiomaServicio.Texto("ColTipo");
            dgvEquipos.Columns["Marca"].HeaderText = IdiomaServicio.Texto("ColMarca");
            dgvEquipos.Columns["Modelo"].HeaderText = IdiomaServicio.Texto("ColModelo");
            // estas columnas no se muestran porque no le sirven al usuario
            dgvEquipos.Columns["ClienteId"].Visible = false;
            dgvEquipos.Columns["Activo"].Visible = false;
        }

        /// <summary>
        /// deja los campos vacios para capturar un equipo nuevo
        /// </summary>
        private void LimpiarCampos()
        {
            _equipoIdSeleccionado = 0;
            cmbTipo.SelectedIndex = -1;
            txtMarca.Clear();
            txtModelo.Clear();
            dgvEquipos.ClearSelection();
        }

        /// <summary>
        /// cuando se cambia de cliente se cargan sus equipos
        /// </summary>
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarEquipos();
            LimpiarCampos();
        }

        /// <summary>
        /// cuando se selecciona una fila se pasan sus datos a los campos
        /// </summary>
        private void dgvEquipos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow == null || !dgvEquipos.CurrentRow.Selected)
            {
                return;
            }

            Equipo equipo = (Equipo)dgvEquipos.CurrentRow.DataBoundItem;
            _equipoIdSeleccionado = equipo.EquipoId;
            cmbTipo.SelectedItem = equipo.Tipo;
            txtMarca.Text = equipo.Marca;
            txtModelo.Text = equipo.Modelo;
        }

        /// <summary>
        /// limpia los campos para capturar un equipo nuevo
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            cmbTipo.Focus();
        }

        /// <summary>
        /// guarda el equipo, si es nuevo lo agrega y si ya existe lo actualiza
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente? cliente = ObtenerClienteSeleccionado();
            int clienteId = cliente == null ? 0 : cliente.ClienteId;
            string tipo = cmbTipo.SelectedItem == null ? "" : cmbTipo.SelectedItem.ToString()!;

            // armamos el equipo con lo que escribio el usuario
            Equipo equipo = new Equipo(_equipoIdSeleccionado, clienteId, tipo,
                txtMarca.Text.Trim(), txtModelo.Text.Trim(), 1);

            // primero validamos, si hay error lo mostramos y no guardamos
            string error = EquipoServicio.Validar(equipo);
            if (error != "")
            {
                MessageBox.Show(error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_equipoIdSeleccionado == 0)
                {
                    EquipoRepositorio.AgregarEquipo(equipo);
                }
                else
                {
                    EquipoRepositorio.ActualizarEquipo(equipo);
                }
                MessageBox.Show("Equipo guardado correctamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEquipos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// da de baja el equipo seleccionado, antes pregunta si esta seguro
        /// </summary>
        private void btnBaja_Click(object sender, EventArgs e)
        {
            if (_equipoIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un equipo de la tabla", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres dar de baja este equipo?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    EquipoRepositorio.DarDeBajaEquipo(_equipoIdSeleccionado);
                    CargarEquipos();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al dar de baja: " + ex.Message, "Error",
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
