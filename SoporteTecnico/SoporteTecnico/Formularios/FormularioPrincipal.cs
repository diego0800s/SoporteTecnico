using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// menu principal del programa
    /// tiene un boton por cada modulo y desde aqui se abren las demas pantallas
    /// </summary>
    public partial class FormularioPrincipal : Form
    {
        /// <summary>
        /// constructor del formulario
        /// </summary>
        public FormularioPrincipal()
        {
            InitializeComponent();
        }

        /// <summary>
        /// al abrir el menu se pone el nombre del negocio que viene del appsettings.json
        /// </summary>
        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            Text = ConfiguracionServicio.Actual.NombreNegocio;
            lblTitulo.Text = ConfiguracionServicio.Actual.NombreNegocio;

            // nos suscribimos al evento propio para enterarnos cuando cambie el idioma
            IdiomaServicio.IdiomaCambiado += IdiomaServicio_IdiomaCambiado;

            // se selecciona el idioma actual en la lista, esto tambien aplica los textos
            cmbIdioma.SelectedIndex = IdiomaServicio.IdiomaActual == "en" ? 1 : 0;
            AplicarIdioma();
        }

        /// <summary>
        /// al cerrar se quita la suscripcion al evento
        /// </summary>
        private void FormularioPrincipal_FormClosed(object? sender, FormClosedEventArgs e)
        {
            IdiomaServicio.IdiomaCambiado -= IdiomaServicio_IdiomaCambiado;
        }

        /// <summary>
        /// cuando el usuario elige otro idioma en la lista se cambia en todo el programa
        /// </summary>
        private void cmbIdioma_SelectedIndexChanged(object sender, EventArgs e)
        {
            IdiomaServicio.CambiarIdioma(cmbIdioma.SelectedIndex == 1 ? "en" : "es");
        }

        /// <summary>
        /// se ejecuta cuando se lanza el evento IdiomaCambiado
        /// </summary>
        private void IdiomaServicio_IdiomaCambiado(object? sender, EventArgs e)
        {
            AplicarIdioma();
        }

        /// <summary>
        /// pone los textos del menu en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            btnClientes.Text = IdiomaServicio.Texto("MenuClientes");
            btnEquipos.Text = IdiomaServicio.Texto("MenuEquipos");
            btnOrdenes.Text = IdiomaServicio.Texto("MenuOrdenes");
            btnCatalogo.Text = IdiomaServicio.Texto("MenuCatalogo");
            btnTablero.Text = IdiomaServicio.Texto("MenuTablero");
            btnConfiguracion.Text = IdiomaServicio.Texto("MenuConfiguracion");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
            lblIdioma.Text = IdiomaServicio.Texto("LblIdioma");
        }

        /// <summary>
        /// abre la pantalla de clientes
        /// </summary>
        private void btnClientes_Click(object sender, EventArgs e)
        {
            // el using libera la ventana de memoria cuando se cierra
            using (FormularioClientes formularioClientes = new FormularioClientes())
            {
                formularioClientes.ShowDialog();
            }
        }

        /// <summary>
        /// abre la pantalla de equipos
        /// </summary>
        private void btnEquipos_Click(object sender, EventArgs e)
        {
            using (FormularioEquipos formularioEquipos = new FormularioEquipos())
            {
                formularioEquipos.ShowDialog();
            }
        }

        /// <summary>
        /// abre la pantalla de ordenes de servicio
        /// </summary>
        private void btnOrdenes_Click(object sender, EventArgs e)
        {
            using (FormularioOrdenes formularioOrdenes = new FormularioOrdenes())
            {
                formularioOrdenes.ShowDialog();
            }
        }

        /// <summary>
        /// abre la pantalla del catalogo de servicios y refacciones
        /// </summary>
        private void btnCatalogo_Click(object sender, EventArgs e)
        {
            using (FormularioCatalogo formularioCatalogo = new FormularioCatalogo())
            {
                formularioCatalogo.ShowDialog();
            }
        }

        /// <summary>
        /// abre el tablero de ordenes activas
        /// </summary>
        private void btnTablero_Click(object sender, EventArgs e)
        {
            using (FormularioTablero formularioTablero = new FormularioTablero())
            {
                formularioTablero.ShowDialog();
            }
        }

        /// <summary>
        /// abre el panel de configuracion
        /// </summary>
        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            using (FormularioConfiguracion formularioConfiguracion = new FormularioConfiguracion())
            {
                formularioConfiguracion.ShowDialog();
            }
            // por si cambio el nombre del negocio
            Text = ConfiguracionServicio.Actual.NombreNegocio;
            lblTitulo.Text = ConfiguracionServicio.Actual.NombreNegocio;
        }

        /// <summary>
        /// cierra el programa
        /// </summary>
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
