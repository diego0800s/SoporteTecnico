using SoporteTecnico.Datos;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// pantalla para registrar consultar buscar modificar y dar de baja clientes
    /// la tabla de la izquierda muestra los clientes y a la derecha se capturan los datos
    /// </summary>
    public partial class FormularioClientes : Form
    {
        // numero del cliente que esta seleccionado, 0 quiere decir que es un cliente nuevo
        private int _clienteIdSeleccionado = 0;

        /// <summary>
        /// constructor del formulario
        /// </summary>
        public FormularioClientes()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloClientes");
            lblBuscar.Text = IdiomaServicio.Texto("LblBuscar");
            lblNombre.Text = IdiomaServicio.Texto("LblNombre");
            lblTelefono.Text = IdiomaServicio.Texto("LblTelefono");
            chkEsMiembro.Text = IdiomaServicio.Texto("ChkEsMiembro");
            btnNuevo.Text = IdiomaServicio.Texto("BtnNuevo");
            btnGuardar.Text = IdiomaServicio.Texto("BtnGuardar");
            btnBaja.Text = IdiomaServicio.Texto("BtnBaja");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
        }

        /// <summary>
        /// se ejecuta al abrir la ventana y carga todos los clientes en la tabla
        /// </summary>
        private void FormularioClientes_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            try
            {
                CargarClientes(ClienteRepositorio.ObtenerClientes());
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// pone la lista de clientes en la tabla y cambia los titulos de las columnas
        /// </summary>
        /// <param name="clientes">lista de clientes a mostrar</param>
        private void CargarClientes(List<Cliente> clientes)
        {
            dgvClientes.DataSource = clientes;
            dgvClientes.Columns["ClienteId"].HeaderText = IdiomaServicio.Texto("ColNo");
            dgvClientes.Columns["Nombre"].HeaderText = IdiomaServicio.Texto("ColNombre");
            dgvClientes.Columns["Telefono"].HeaderText = IdiomaServicio.Texto("ColTelefono");
            dgvClientes.Columns["EsMiembro"].HeaderText = IdiomaServicio.Texto("ColMiembro");
            // la columna Activo no se muestra porque solo salen los activos
            dgvClientes.Columns["Activo"].Visible = false;
        }

        /// <summary>
        /// deja los cuadros de texto vacios para capturar un cliente nuevo
        /// </summary>
        private void LimpiarCampos()
        {
            _clienteIdSeleccionado = 0;
            txtNombre.Clear();
            txtTelefono.Clear();
            chkEsMiembro.Checked = false;
            dgvClientes.ClearSelection();
            txtNombre.Focus();
        }

        /// <summary>
        /// busqueda en tiempo real, cada que el usuario escribe se vuelve a buscar
        /// </summary>
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(ClienteRepositorio.BuscarClientes(txtBuscar.Text.Trim()));
        }

        /// <summary>
        /// cuando se selecciona una fila se pasan sus datos a los cuadros de texto
        /// </summary>
        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            // si no hay fila seleccionada no hacemos nada
            if (dgvClientes.CurrentRow == null || !dgvClientes.CurrentRow.Selected)
            {
                return;
            }

            Cliente cliente = (Cliente)dgvClientes.CurrentRow.DataBoundItem;
            _clienteIdSeleccionado = cliente.ClienteId;
            txtNombre.Text = cliente.Nombre;
            txtTelefono.Text = cliente.Telefono;
            chkEsMiembro.Checked = cliente.EsMiembro == 1;
        }

        /// <summary>
        /// en el telefono solo se dejan escribir numeros
        /// </summary>
        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // si no es numero ni la tecla de borrar se cancela la tecla
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// limpia los campos para capturar un cliente nuevo
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// guarda el cliente, si es nuevo lo agrega y si ya existe lo actualiza
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // armamos el cliente con lo que escribio el usuario
            Cliente cliente = new Cliente(_clienteIdSeleccionado, txtNombre.Text.Trim(),
                txtTelefono.Text.Trim(), chkEsMiembro.Checked ? 1 : 0, 1);

            // primero validamos, si hay error lo mostramos y no guardamos
            string error = ClienteServicio.Validar(cliente);
            if (error != "")
            {
                MessageBox.Show(error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_clienteIdSeleccionado == 0)
                {
                    ClienteRepositorio.AgregarCliente(cliente);
                }
                else
                {
                    ClienteRepositorio.ActualizarCliente(cliente);
                }
                MessageBox.Show("Cliente guardado correctamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // recargamos la tabla con los datos nuevos
                txtBuscar.Clear();
                CargarClientes(ClienteRepositorio.ObtenerClientes());
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// da de baja al cliente seleccionado, antes pregunta si esta seguro
        /// </summary>
        private void btnBaja_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un cliente de la tabla", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres dar de baja a este cliente?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    ClienteRepositorio.DarDeBajaCliente(_clienteIdSeleccionado);
                    txtBuscar.Clear();
                    CargarClientes(ClienteRepositorio.ObtenerClientes());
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
