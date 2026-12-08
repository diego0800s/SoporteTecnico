namespace SoporteTecnico.Formularios
{
    partial class FormularioConfiguracion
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
            lblNombreNegocio = new Label();
            txtNombreNegocio = new TextBox();
            lblTasa = new Label();
            nudTasa = new NumericUpDown();
            lblHoraApertura = new Label();
            dtpHoraApertura = new DateTimePicker();
            lblHoraCierre = new Label();
            dtpHoraCierre = new DateTimePicker();
            lblMoneda = new Label();
            cmbMoneda = new ComboBox();
            lblIdioma = new Label();
            cmbIdioma = new ComboBox();
            lblCadenaConexion = new Label();
            txtCadenaConexion = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTasa).BeginInit();

            SuspendLayout();
            // 
            // lblNombreNegocio
            // 
            lblNombreNegocio.AutoSize = true;
            lblNombreNegocio.Location = new Point(20, 20);
            lblNombreNegocio.Text = "Nombre del negocio:";
            lblNombreNegocio.Name = "lblNombreNegocio";
            lblNombreNegocio.TabIndex = 0;
            // 
            // txtNombreNegocio
            // 
            txtNombreNegocio.Location = new Point(20, 40);
            txtNombreNegocio.Size = new Size(420, 23);
            txtNombreNegocio.MaxLength = 100;
            txtNombreNegocio.Name = "txtNombreNegocio";
            txtNombreNegocio.TabIndex = 1;
            // 
            // lblTasa
            // 
            lblTasa.AutoSize = true;
            lblTasa.Location = new Point(20, 75);
            lblTasa.Text = "Impuesto (%):";
            lblTasa.Name = "lblTasa";
            lblTasa.TabIndex = 2;
            // 
            // nudTasa
            // 
            nudTasa.DecimalPlaces = 2;
            nudTasa.Location = new Point(20, 95);
            nudTasa.Size = new Size(110, 23);
            nudTasa.Name = "nudTasa";
            nudTasa.TabIndex = 3;
            // 
            // lblHoraApertura
            // 
            lblHoraApertura.AutoSize = true;
            lblHoraApertura.Location = new Point(150, 75);
            lblHoraApertura.Text = "Hora de apertura:";
            lblHoraApertura.Name = "lblHoraApertura";
            lblHoraApertura.TabIndex = 4;
            // 
            // dtpHoraApertura
            // 
            dtpHoraApertura.CustomFormat = "HH:mm";
            dtpHoraApertura.Format = DateTimePickerFormat.Custom;
            dtpHoraApertura.Location = new Point(150, 95);
            dtpHoraApertura.Size = new Size(130, 23);
            dtpHoraApertura.ShowUpDown = true;
            dtpHoraApertura.Name = "dtpHoraApertura";
            dtpHoraApertura.TabIndex = 5;
            // 
            // lblHoraCierre
            // 
            lblHoraCierre.AutoSize = true;
            lblHoraCierre.Location = new Point(300, 75);
            lblHoraCierre.Text = "Hora de cierre:";
            lblHoraCierre.Name = "lblHoraCierre";
            lblHoraCierre.TabIndex = 6;
            // 
            // dtpHoraCierre
            // 
            dtpHoraCierre.CustomFormat = "HH:mm";
            dtpHoraCierre.Format = DateTimePickerFormat.Custom;
            dtpHoraCierre.Location = new Point(300, 95);
            dtpHoraCierre.Size = new Size(130, 23);
            dtpHoraCierre.ShowUpDown = true;
            dtpHoraCierre.Name = "dtpHoraCierre";
            dtpHoraCierre.TabIndex = 7;
            // 
            // lblMoneda
            // 
            lblMoneda.AutoSize = true;
            lblMoneda.Location = new Point(20, 130);
            lblMoneda.Text = "Moneda:";
            lblMoneda.Name = "lblMoneda";
            lblMoneda.TabIndex = 8;
            // 
            // cmbMoneda
            // 
            cmbMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMoneda.Location = new Point(20, 150);
            cmbMoneda.Size = new Size(110, 23);
            cmbMoneda.Items.AddRange(new object[] { "MXN", "USD" });
            cmbMoneda.Name = "cmbMoneda";
            cmbMoneda.TabIndex = 9;
            // 
            // lblIdioma
            // 
            lblIdioma.AutoSize = true;
            lblIdioma.Location = new Point(150, 130);
            lblIdioma.Text = "Idioma por defecto:";
            lblIdioma.Name = "lblIdioma";
            lblIdioma.TabIndex = 10;
            // 
            // cmbIdioma
            // 
            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdioma.Location = new Point(150, 150);
            cmbIdioma.Size = new Size(130, 23);
            cmbIdioma.Items.AddRange(new object[] { "Español", "English" });
            cmbIdioma.Name = "cmbIdioma";
            cmbIdioma.TabIndex = 11;
            // 
            // lblCadenaConexion
            // 
            lblCadenaConexion.AutoSize = true;
            lblCadenaConexion.Location = new Point(20, 185);
            lblCadenaConexion.Text = "Cadena de conexión a SQL Server:";
            lblCadenaConexion.Name = "lblCadenaConexion";
            lblCadenaConexion.TabIndex = 12;
            // 
            // txtCadenaConexion
            // 
            txtCadenaConexion.Location = new Point(20, 205);
            txtCadenaConexion.Size = new Size(420, 60);
            txtCadenaConexion.Multiline = true;
            txtCadenaConexion.Name = "txtCadenaConexion";
            txtCadenaConexion.TabIndex = 13;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(205, 315);
            btnGuardar.Size = new Size(115, 40);
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.TabIndex = 14;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(325, 315);
            btnCancelar.Size = new Size(115, 40);
            btnCancelar.Text = "&Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.TabIndex = 15;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormularioConfiguracion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(460, 370);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtCadenaConexion);
            Controls.Add(lblCadenaConexion);
            Controls.Add(cmbIdioma);
            Controls.Add(lblIdioma);
            Controls.Add(cmbMoneda);
            Controls.Add(lblMoneda);
            Controls.Add(dtpHoraCierre);
            Controls.Add(lblHoraCierre);
            Controls.Add(dtpHoraApertura);
            Controls.Add(lblHoraApertura);
            Controls.Add(nudTasa);
            Controls.Add(lblTasa);
            Controls.Add(txtNombreNegocio);
            Controls.Add(lblNombreNegocio);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormularioConfiguracion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuración";
            Load += FormularioConfiguracion_Load;
            ((System.ComponentModel.ISupportInitialize)nudTasa).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreNegocio;
        private TextBox txtNombreNegocio;
        private Label lblTasa;
        private NumericUpDown nudTasa;
        private Label lblHoraApertura;
        private DateTimePicker dtpHoraApertura;
        private Label lblHoraCierre;
        private DateTimePicker dtpHoraCierre;
        private Label lblMoneda;
        private ComboBox cmbMoneda;
        private Label lblIdioma;
        private ComboBox cmbIdioma;
        private Label lblCadenaConexion;
        private TextBox txtCadenaConexion;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
