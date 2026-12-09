namespace SoporteTecnico.Formularios
{
    partial class FormularioOrdenes
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblOrdenes = new Label();
            dgvOrdenes = new DataGridView();
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblEquipo = new Label();
            cmbEquipo = new ComboBox();
            lblTecnico = new Label();
            cmbTecnico = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblHoraInicio = new Label();
            dtpHoraInicio = new DateTimePicker();
            lblHoraFin = new Label();
            dtpHoraFin = new DateTimePicker();
            lblTipoServicio = new Label();
            cmbTipoServicio = new ComboBox();
            lblEstatus = new Label();
            cmbEstatus = new ComboBox();
            lblDiagnostico = new Label();
            txtDiagnostico = new TextBox();
            lblArticulo = new Label();
            cmbArticulo = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            btnAgregar = new Button();
            btnQuitar = new Button();
            dgvDetalle = new DataGridView();
            lblSubtotal = new Label();
            lblImpuesto = new Label();
            lblTotal = new Label();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnSalir = new Button();
            btnExportar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            // 
            // lblOrdenes
            // 
            lblOrdenes.AutoSize = true;
            lblOrdenes.Location = new Point(12, 12);
            lblOrdenes.Text = "Órdenes:";
            lblOrdenes.Name = "lblOrdenes";
            lblOrdenes.TabIndex = 0;
            // 
            // dgvOrdenes
            // 
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AllowUserToDeleteRows = false;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.BackgroundColor = Color.White;
            dgvOrdenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrdenes.Location = new Point(12, 35);
            dgvOrdenes.Size = new Size(440, 550);
            dgvOrdenes.MultiSelect = false;
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.RowHeadersVisible = false;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.TabIndex = 1;
            dgvOrdenes.SelectionChanged += dgvOrdenes_SelectionChanged;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(470, 35);
            lblCliente.Text = "Cliente:";
            lblCliente.Name = "lblCliente";
            lblCliente.TabIndex = 2;
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.Location = new Point(470, 55);
            cmbCliente.Size = new Size(290, 23);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.TabIndex = 3;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Location = new Point(470, 90);
            lblEquipo.Text = "Equipo:";
            lblEquipo.Name = "lblEquipo";
            lblEquipo.TabIndex = 4;
            // 
            // cmbEquipo
            // 
            cmbEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipo.Location = new Point(470, 110);
            cmbEquipo.Size = new Size(290, 23);
            cmbEquipo.Name = "cmbEquipo";
            cmbEquipo.TabIndex = 5;
            // 
            // lblTecnico
            // 
            lblTecnico.AutoSize = true;
            lblTecnico.Location = new Point(470, 145);
            lblTecnico.Text = "Técnico:";
            lblTecnico.Name = "lblTecnico";
            lblTecnico.TabIndex = 6;
            // 
            // cmbTecnico
            // 
            cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTecnico.Location = new Point(470, 165);
            cmbTecnico.Size = new Size(290, 23);
            cmbTecnico.Name = "cmbTecnico";
            cmbTecnico.TabIndex = 7;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(470, 200);
            lblFecha.Text = "Fecha:";
            lblFecha.Name = "lblFecha";
            lblFecha.TabIndex = 8;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(470, 220);
            dtpFecha.Size = new Size(290, 23);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.TabIndex = 9;
            dtpFecha.ValueChanged += dtpFechaHora_ValueChanged;
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(470, 255);
            lblHoraInicio.Text = "Hora inicio:";
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.TabIndex = 10;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(470, 275);
            dtpHoraInicio.Size = new Size(140, 23);
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.TabIndex = 11;
            dtpHoraInicio.ValueChanged += dtpFechaHora_ValueChanged;
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(620, 255);
            lblHoraFin.Text = "Hora fin:";
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.TabIndex = 12;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(620, 275);
            dtpHoraFin.Size = new Size(140, 23);
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.TabIndex = 13;
            dtpHoraFin.ValueChanged += dtpFechaHora_ValueChanged;
            // 
            // lblTipoServicio
            // 
            lblTipoServicio.AutoSize = true;
            lblTipoServicio.Location = new Point(470, 310);
            lblTipoServicio.Text = "Tipo de servicio:";
            lblTipoServicio.Name = "lblTipoServicio";
            lblTipoServicio.TabIndex = 14;
            // 
            // cmbTipoServicio
            // 
            cmbTipoServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoServicio.Location = new Point(470, 330);
            cmbTipoServicio.Size = new Size(140, 23);
            cmbTipoServicio.Name = "cmbTipoServicio";
            cmbTipoServicio.TabIndex = 15;
            cmbTipoServicio.SelectedIndexChanged += cmbTipoServicio_SelectedIndexChanged;
            // 
            // lblEstatus
            // 
            lblEstatus.AutoSize = true;
            lblEstatus.Location = new Point(620, 310);
            lblEstatus.Text = "Estatus:";
            lblEstatus.Name = "lblEstatus";
            lblEstatus.TabIndex = 16;
            // 
            // cmbEstatus
            // 
            cmbEstatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstatus.Location = new Point(620, 330);
            cmbEstatus.Size = new Size(140, 23);
            cmbEstatus.Name = "cmbEstatus";
            cmbEstatus.TabIndex = 17;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Location = new Point(470, 365);
            lblDiagnostico.Text = "Diagnóstico:";
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.TabIndex = 18;
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(470, 385);
            txtDiagnostico.Size = new Size(290, 80);
            txtDiagnostico.MaxLength = 300;
            txtDiagnostico.Multiline = true;
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.TabIndex = 19;
            // 
            // lblArticulo
            // 
            lblArticulo.AutoSize = true;
            lblArticulo.Location = new Point(780, 35);
            lblArticulo.Text = "Servicio o refacción:";
            lblArticulo.Name = "lblArticulo";
            lblArticulo.TabIndex = 20;
            // 
            // cmbArticulo
            // 
            cmbArticulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArticulo.Location = new Point(780, 55);
            cmbArticulo.Size = new Size(300, 23);
            cmbArticulo.Name = "cmbArticulo";
            cmbArticulo.TabIndex = 21;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(780, 90);
            lblCantidad.Text = "Cantidad:";
            lblCantidad.Name = "lblCantidad";
            lblCantidad.TabIndex = 22;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(780, 110);
            nudCantidad.Size = new Size(80, 23);
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.TabIndex = 23;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(870, 105);
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.Text = "&Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Name = "btnAgregar";
            btnAgregar.TabIndex = 24;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(980, 105);
            btnQuitar.Size = new Size(100, 30);
            btnQuitar.Text = "&Quitar";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Name = "btnQuitar";
            btnQuitar.TabIndex = 25;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(780, 145);
            dgvDetalle.Size = new Size(300, 220);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.TabIndex = 26;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(780, 380);
            lblSubtotal.Text = "Subtotal: $0.00";
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.TabIndex = 27;
            // 
            // lblImpuesto
            // 
            lblImpuesto.AutoSize = true;
            lblImpuesto.Location = new Point(780, 405);
            lblImpuesto.Text = "IVA: $0.00";
            lblImpuesto.Name = "lblImpuesto";
            lblImpuesto.TabIndex = 28;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(780, 430);
            lblTotal.Text = "Total: $0.00";
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 29;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(470, 520);
            btnNuevo.Size = new Size(115, 40);
            btnNuevo.Text = "&Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Name = "btnNuevo";
            btnNuevo.TabIndex = 30;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(595, 520);
            btnGuardar.Size = new Size(115, 40);
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.TabIndex = 31;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(965, 520);
            btnSalir.Size = new Size(115, 40);
            btnSalir.Text = "&Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Name = "btnSalir";
            btnSalir.TabIndex = 32;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(720, 520);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(115, 40);
            btnExportar.TabIndex = 40;
            btnExportar.Text = "&Exportar CSV";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // FormularioOrdenes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1100, 600);
            Controls.Add(btnExportar);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(lblTotal);
            Controls.Add(lblImpuesto);
            Controls.Add(lblSubtotal);
            Controls.Add(dgvDetalle);
            Controls.Add(btnQuitar);
            Controls.Add(btnAgregar);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbArticulo);
            Controls.Add(lblArticulo);
            Controls.Add(txtDiagnostico);
            Controls.Add(lblDiagnostico);
            Controls.Add(cmbEstatus);
            Controls.Add(lblEstatus);
            Controls.Add(cmbTipoServicio);
            Controls.Add(lblTipoServicio);
            Controls.Add(dtpHoraFin);
            Controls.Add(lblHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(lblHoraInicio);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbTecnico);
            Controls.Add(lblTecnico);
            Controls.Add(cmbEquipo);
            Controls.Add(lblEquipo);
            Controls.Add(cmbCliente);
            Controls.Add(lblCliente);
            Controls.Add(dgvOrdenes);
            Controls.Add(lblOrdenes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormularioOrdenes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Órdenes de servicio";
            Load += FormularioOrdenes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOrdenes;
        private DataGridView dgvOrdenes;
        private Label lblCliente;
        private ComboBox cmbCliente;
        private Label lblEquipo;
        private ComboBox cmbEquipo;
        private Label lblTecnico;
        private ComboBox cmbTecnico;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblHoraInicio;
        private DateTimePicker dtpHoraInicio;
        private Label lblHoraFin;
        private DateTimePicker dtpHoraFin;
        private Label lblTipoServicio;
        private ComboBox cmbTipoServicio;
        private Label lblEstatus;
        private ComboBox cmbEstatus;
        private Label lblDiagnostico;
        private TextBox txtDiagnostico;
        private Label lblArticulo;
        private ComboBox cmbArticulo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnAgregar;
        private Button btnQuitar;
        private DataGridView dgvDetalle;
        private Label lblSubtotal;
        private Label lblImpuesto;
        private Label lblTotal;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnSalir;
        private Button btnExportar;
    }
}
