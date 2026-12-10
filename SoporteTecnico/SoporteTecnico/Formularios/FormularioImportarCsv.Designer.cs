namespace SoporteTecnico.Formularios
{
    partial class FormularioImportarCsv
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
            lblArchivo = new Label();
            txtArchivo = new TextBox();
            btnSeleccionar = new Button();
            lblVistaPrevia = new Label();
            dgvVistaPrevia = new DataGridView();
            lblErrores = new Label();
            lstErrores = new ListBox();
            lblResumen = new Label();
            btnSincronizar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).BeginInit();

            SuspendLayout();
            // 
            // lblArchivo
            // 
            lblArchivo.AutoSize = true;
            lblArchivo.Location = new Point(12, 15);
            lblArchivo.Text = "Archivo:";
            lblArchivo.Name = "lblArchivo";
            lblArchivo.TabIndex = 0;
            // 
            // txtArchivo
            // 
            txtArchivo.Location = new Point(70, 12);
            txtArchivo.Size = new Size(520, 23);
            txtArchivo.ReadOnly = true;
            txtArchivo.Name = "txtArchivo";
            txtArchivo.TabIndex = 1;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(600, 8);
            btnSeleccionar.Size = new Size(130, 30);
            btnSeleccionar.Text = "&Seleccionar...";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.TabIndex = 2;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // lblVistaPrevia
            // 
            lblVistaPrevia.AutoSize = true;
            lblVistaPrevia.Location = new Point(12, 50);
            lblVistaPrevia.Text = "Vista previa (lo que se va a guardar):";
            lblVistaPrevia.Name = "lblVistaPrevia";
            lblVistaPrevia.TabIndex = 3;
            // 
            // dgvVistaPrevia
            // 
            dgvVistaPrevia.AllowUserToAddRows = false;
            dgvVistaPrevia.AllowUserToDeleteRows = false;
            dgvVistaPrevia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVistaPrevia.BackgroundColor = Color.White;
            dgvVistaPrevia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVistaPrevia.Location = new Point(12, 70);
            dgvVistaPrevia.Size = new Size(450, 330);
            dgvVistaPrevia.MultiSelect = false;
            dgvVistaPrevia.ReadOnly = true;
            dgvVistaPrevia.RowHeadersVisible = false;
            dgvVistaPrevia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVistaPrevia.Name = "dgvVistaPrevia";
            dgvVistaPrevia.TabIndex = 4;
            // 
            // lblErrores
            // 
            lblErrores.AutoSize = true;
            lblErrores.Location = new Point(480, 50);
            lblErrores.Text = "Bitácora de errores por línea:";
            lblErrores.Name = "lblErrores";
            lblErrores.TabIndex = 5;
            // 
            // lstErrores
            // 
            lstErrores.HorizontalScrollbar = true;
            lstErrores.ItemHeight = 15;
            lstErrores.Location = new Point(480, 70);
            lstErrores.Size = new Size(250, 334);
            lstErrores.Name = "lstErrores";
            lstErrores.TabIndex = 6;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(12, 415);
            lblResumen.Text = "Selecciona un archivo CSV";
            lblResumen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumen.Name = "lblResumen";
            lblResumen.TabIndex = 7;
            // 
            // btnSincronizar
            // 
            btnSincronizar.Location = new Point(480, 410);
            btnSincronizar.Size = new Size(140, 35);
            btnSincronizar.Text = "&Guardar en la base";
            btnSincronizar.UseVisualStyleBackColor = true;
            btnSincronizar.Name = "btnSincronizar";
            btnSincronizar.TabIndex = 8;
            btnSincronizar.Click += btnSincronizar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(630, 410);
            btnSalir.Size = new Size(100, 35);
            btnSalir.Text = "&Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Name = "btnSalir";
            btnSalir.TabIndex = 9;
            btnSalir.Click += btnSalir_Click;
            // 
            // FormularioImportarCsv
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(745, 460);
            Controls.Add(btnSalir);
            Controls.Add(btnSincronizar);
            Controls.Add(lblResumen);
            Controls.Add(lstErrores);
            Controls.Add(lblErrores);
            Controls.Add(dgvVistaPrevia);
            Controls.Add(lblVistaPrevia);
            Controls.Add(btnSeleccionar);
            Controls.Add(txtArchivo);
            Controls.Add(lblArchivo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormularioImportarCsv";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Importar catálogo desde CSV";
            Load += FormularioImportarCsv_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblArchivo;
        private TextBox txtArchivo;
        private Button btnSeleccionar;
        private Label lblVistaPrevia;
        private DataGridView dgvVistaPrevia;
        private Label lblErrores;
        private ListBox lstErrores;
        private Label lblResumen;
        private Button btnSincronizar;
        private Button btnSalir;
    }
}

