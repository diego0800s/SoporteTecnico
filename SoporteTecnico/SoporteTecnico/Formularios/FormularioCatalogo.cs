using SoporteTecnico.Datos;
using SoporteTecnico.Modelos;
using SoporteTecnico.Servicios;

namespace SoporteTecnico.Formularios
{
    /// <summary>
    /// pantalla para agregar modificar y eliminar servicios y refacciones del catalogo
    /// </summary>
    public partial class FormularioCatalogo : Form
    {
        // lista completa del catalogo, se usa para filtrar sin ir a la base cada vez
        private List<ArticuloCatalogo> _articulos = new List<ArticuloCatalogo>();

        // codigo del articulo seleccionado, vacio quiere decir que es nuevo
        private string _codigoSeleccionado = "";

        /// <summary>
        /// constructor del formulario
        /// </summary>
        public FormularioCatalogo()
        {
            InitializeComponent();
        }

        /// <summary>
        /// pone los textos de la pantalla en el idioma actual
        /// </summary>
        private void AplicarIdioma()
        {
            Text = IdiomaServicio.Texto("TituloCatalogo");
            lblBuscar.Text = IdiomaServicio.Texto("LblBuscar");
            lblCodigo.Text = IdiomaServicio.Texto("LblCodigo");
            lblNombre.Text = IdiomaServicio.Texto("LblNombre");
            lblPrecio.Text = IdiomaServicio.Texto("LblPrecio");
            btnNuevo.Text = IdiomaServicio.Texto("BtnNuevo");
            btnGuardar.Text = IdiomaServicio.Texto("BtnGuardar");
            btnEliminar.Text = IdiomaServicio.Texto("BtnEliminar");
            btnImportar.Text = IdiomaServicio.Texto("BtnImportar");
            btnSalir.Text = IdiomaServicio.Texto("BtnSalir");
        }

        /// <summary>
        /// se ejecuta al abrir la ventana y carga el catalogo
        /// </summary>
        private void FormularioCatalogo_Load(object sender, EventArgs e)
        {
            AplicarIdioma();
            try
            {
                RecargarCatalogo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// vuelve a leer el catalogo de la base y lo muestra en la tabla
        /// </summary>
        private void RecargarCatalogo()
        {
            _articulos = CatalogoRepositorio.ObtenerCatalogo();
            txtBuscar.Clear();
            MostrarArticulos(_articulos);
            LimpiarCampos();
        }

        /// <summary>
        /// pone la lista en la tabla y cambia los titulos de las columnas
        /// </summary>
        /// <param name="articulos">lista a mostrar</param>
        private void MostrarArticulos(List<ArticuloCatalogo> articulos)
        {
            dgvCatalogo.DataSource = articulos;
            dgvCatalogo.Columns["Codigo"].HeaderText = IdiomaServicio.Texto("ColCodigo");
            dgvCatalogo.Columns["Nombre"].HeaderText = IdiomaServicio.Texto("ColNombre");
            dgvCatalogo.Columns["Precio"].HeaderText = IdiomaServicio.Texto("ColPrecio");
            // el precio se muestra con formato de dinero ej $1,200.00
            dgvCatalogo.Columns["Precio"].DefaultCellStyle.Format = "C2";
        }

        /// <summary>
        /// deja los campos vacios para capturar un articulo nuevo
        /// </summary>
        private void LimpiarCampos()
        {
            _codigoSeleccionado = "";
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            // en uno nuevo si se puede escribir el codigo
            txtCodigo.ReadOnly = false;
            dgvCatalogo.ClearSelection();
        }

        /// <summary>
        /// busqueda en tiempo real por codigo o nombre
        /// </summary>
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            MostrarArticulos(CatalogoServicio.Filtrar(_articulos, txtBuscar.Text.Trim()));
        }

        /// <summary>
        /// cuando se selecciona una fila se pasan sus datos a los campos
        /// </summary>
        private void dgvCatalogo_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCatalogo.CurrentRow == null || !dgvCatalogo.CurrentRow.Selected)
            {
                return;
            }

            ArticuloCatalogo articulo = (ArticuloCatalogo)dgvCatalogo.CurrentRow.DataBoundItem;
            _codigoSeleccionado = articulo.Codigo;
            txtCodigo.Text = articulo.Codigo;
            txtNombre.Text = articulo.Nombre;
            txtPrecio.Text = articulo.Precio.ToString();
            // el codigo es la llave primaria asi que no se deja cambiar
            txtCodigo.ReadOnly = true;
        }

        /// <summary>
        /// en el precio solo se dejan escribir numeros y un punto
        /// </summary>
        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool esPunto = e.KeyChar == '.' && !txtPrecio.Text.Contains('.');
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !esPunto)
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// limpia los campos para capturar un articulo nuevo
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtCodigo.Focus();
        }

        /// <summary>
        /// guarda el articulo, si es nuevo lo agrega y si ya existe lo actualiza
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // el precio se convierte de texto a numero, si no se puede se avisa
            if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio))
            {
                MessageBox.Show("Escribe un precio valido", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // el codigo se guarda en mayusculas para que todos queden iguales
            ArticuloCatalogo articulo = new ArticuloCatalogo(
                txtCodigo.Text.Trim().ToUpper(), txtNombre.Text.Trim(), precio);

            string error = CatalogoServicio.Validar(articulo);
            if (error != "")
            {
                MessageBox.Show(error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_codigoSeleccionado == "")
                {
                    // si es nuevo revisamos que el codigo no este repetido
                    if (CatalogoRepositorio.ExisteCodigo(articulo.Codigo))
                    {
                        MessageBox.Show("Ya existe un articulo con ese codigo", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    CatalogoRepositorio.AgregarArticulo(articulo);
                }
                else
                {
                    CatalogoRepositorio.ActualizarArticulo(articulo);
                }
                MessageBox.Show("Articulo guardado correctamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecargarCatalogo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// elimina el articulo seleccionado, antes pregunta si esta seguro
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_codigoSeleccionado == "")
            {
                MessageBox.Show("Selecciona un articulo de la tabla", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres eliminar este articulo?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    CatalogoRepositorio.EliminarArticulo(_codigoSeleccionado);
                    RecargarCatalogo();
                }
                catch (Exception)
                {
                    // casi siempre falla porque el articulo ya se uso en una orden
                    MessageBox.Show("No se puede eliminar porque ya se uso en alguna orden", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>
        /// abre la pantalla para importar el catalogo desde un csv
        /// </summary>
        private void btnImportar_Click(object sender, EventArgs e)
        {
            using (FormularioImportarCsv formularioImportar = new FormularioImportarCsv())
            {
                formularioImportar.ShowDialog();
            }
            // se recarga por si se importaron articulos
            RecargarCatalogo();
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
