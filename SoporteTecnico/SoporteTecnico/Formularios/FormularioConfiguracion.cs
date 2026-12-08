using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// panel para cambiar los datos del appsettings.json desde el programa
    /// </summary>
    public partial class FormularioConfiguracion : Form
    {
        // codigos de idioma en el mismo orden que la lista cmbIdioma
        private readonly string[] _codigosIdioma = { "es", "en" };

        /// <summary>
        /// constructor
        /// </summary>
        public FormularioConfiguracion()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloConfiguracion");
            lblNombreNegocio.Text = IdiomaServicio.Texto("LblNombreNegocio");
            lblTasa.Text = IdiomaServicio.Texto("LblTasa");
            lblHoraApertura.Text = IdiomaServicio.Texto("LblHoraApertura");
            lblHoraCierre.Text = IdiomaServicio.Texto("LblHoraCierre");
            lblMoneda.Text = IdiomaServicio.Texto("LblMoneda");
            lblIdioma.Text = IdiomaServicio.Texto("LblIdiomaDefecto");
            lblCadenaConexion.Text = IdiomaServicio.Texto("LblCadenaConexion");
            btnGuardar.Text = IdiomaServicio.Texto("BtnGuardar");
            btnCancelar.Text = IdiomaServicio.Texto("BtnCancelar");
        }

        /// <summary>
        /// pone en los controles la configuracion actual
        /// </summary>
        private void FormularioConfiguracion_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            Configuracion actual = ConfiguracionServicio.Actual;

            txtNombreNegocio.Text = actual.NombreNegocio;
            // en el json es 0.16 y en pantalla se ve como 16
            nudTasa.Value = actual.TasaImpuesto * 100;
            dtpHoraApertura.Value = DateTime.Today.Add(TimeSpan.Parse(actual.HoraApertura));
            dtpHoraCierre.Value = DateTime.Today.Add(TimeSpan.Parse(actual.HoraCierre));
            cmbMoneda.SelectedItem = actual.Moneda;
            cmbIdioma.SelectedIndex = Array.IndexOf(_codigosIdioma, actual.Idioma);
            txtCadenaConexion.Text = actual.CadenaConexion;
        }

        /// <summary>
        /// valida y guarda los cambios en el json
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Configuracion nueva = new Configuracion();
            nueva.NombreNegocio = txtNombreNegocio.Text.Trim();
            nueva.TasaImpuesto = nudTasa.Value / 100;
            nueva.HoraApertura = dtpHoraApertura.Value.ToString("HH:mm");
            nueva.HoraCierre = dtpHoraCierre.Value.ToString("HH:mm");
            nueva.Moneda = cmbMoneda.SelectedItem == null ? "MXN" : cmbMoneda.SelectedItem.ToString()!;
            nueva.Idioma = cmbIdioma.SelectedIndex < 0 ? "es" : _codigosIdioma[cmbIdioma.SelectedIndex];
            nueva.CadenaConexion = txtCadenaConexion.Text.Trim();

            string error = ConfiguracionServicio.Validar(nueva);
            if (error != "")
            {
                MessageBox.Show(error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ConfiguracionServicio.Guardar(nueva);
                MessageBox.Show("Configuracion guardada correctamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// cierra sin guardar
        /// </summary>
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
