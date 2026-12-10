using SoporteTecnico.Datos;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// pantalla para importar el catalogo desde un csv
    /// primero se ve la vista previa y los errores, luego se guarda
    /// </summary>
    public partial class FormularioImportarCsv : Form
    {
        // resultado de leer el archivo, null si todavia no se elige
        private ResultadoImportacion? _resultado = null;

        /// <summary>
        /// constructor
        /// </summary>
        public FormularioImportarCsv()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloImportar");
            lblArchivo.Text = IdiomaServicio.Texto("LblArchivo");
            btnSeleccionar.Text = IdiomaServicio.Texto("BtnSeleccionar");
            lblVistaPrevia.Text = IdiomaServicio.Texto("LblVistaPrevia");
            lblErrores.Text = IdiomaServicio.Texto("LblErrores");
            lblResumen.Text = IdiomaServicio.Texto("ResumenInicial");
            btnSincronizar.Text = IdiomaServicio.Texto("BtnSincronizar");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
        }

        /// <summary>
        /// al abrir no hay nada que guardar
        /// </summary>
        private void FormularioImportarCsv_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            btnSincronizar.Enabled = false;
        }

        /// <summary>
        /// elige el archivo y muestra la vista previa
        /// </summary>
        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Filter = "Archivos CSV (*.csv)|*.csv";
                if (dialogo.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _resultado = CsvServicio.LeerCatalogo(dialogo.FileName);
                    txtArchivo.Text = dialogo.FileName;

                    dgvVistaPrevia.DataSource = _resultado.Articulos;
                    dgvVistaPrevia.Columns["Codigo"].HeaderText = IdiomaServicio.Texto("ColCodigo");
                    dgvVistaPrevia.Columns["Precio"].DefaultCellStyle.Format = "C2";

                    lstErrores.Items.Clear();
                    foreach (string error in _resultado.Errores)
                    {
                        lstErrores.Items.Add(error);
                    }

                    lblResumen.Text = string.Format(IdiomaServicio.Texto("ResumenImportacion"),
                        _resultado.Articulos.Count, _resultado.Errores.Count);
                    btnSincronizar.Enabled = _resultado.Articulos.Count > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo leer el archivo: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// guarda en la base los articulos de la vista previa
        /// </summary>
        private void btnSincronizar_Click(object sender, EventArgs e)
        {
            if (_resultado == null)
            {
                return;
            }

            try
            {
                CatalogoRepositorio.SincronizarCatalogo(_resultado.Articulos, out int insertados, out int actualizados);
                MessageBox.Show("Se agregaron " + insertados + " y se actualizaron " + actualizados + " artículos",
                    "Importación terminada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar, no se guardo nada: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// cierra sin guardar
        /// </summary>
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
