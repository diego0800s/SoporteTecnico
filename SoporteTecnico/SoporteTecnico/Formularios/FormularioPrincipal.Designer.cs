namespace SoporteTecnico.Formularios
{
    partial class FormularioPrincipal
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
            lblTitulo = new Label();
            btnClientes = new Button();
            btnEquipos = new Button();
            btnOrdenes = new Button();
            btnCatalogo = new Button();
            btnTablero = new Button();
            btnConfiguracion = new Button();
            btnSalir = new Button();
            lblIdioma = new Label();
            cmbIdioma = new ComboBox();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(640, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Soporte tecnico";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClientes
            // 
            btnClientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClientes.Location = new Point(20, 80);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(200, 80);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "&Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnEquipos
            // 
            btnEquipos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnEquipos.Location = new Point(240, 80);
            btnEquipos.Name = "btnEquipos";
            btnEquipos.Size = new Size(200, 80);
            btnEquipos.TabIndex = 2;
            btnEquipos.Text = "&Equipos";
            btnEquipos.UseVisualStyleBackColor = true;
            btnEquipos.Click += btnEquipos_Click;
            // 
            // btnOrdenes
            // 
            btnOrdenes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOrdenes.Location = new Point(460, 80);
            btnOrdenes.Name = "btnOrdenes";
            btnOrdenes.Size = new Size(200, 80);
            btnOrdenes.TabIndex = 3;
            btnOrdenes.Text = "&Órdenes";
            btnOrdenes.UseVisualStyleBackColor = true;
            btnOrdenes.Click += btnOrdenes_Click;
            // 
            // btnCatalogo
            // 
            btnCatalogo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCatalogo.Location = new Point(20, 180);
            btnCatalogo.Name = "btnCatalogo";
            btnCatalogo.Size = new Size(200, 80);
            btnCatalogo.TabIndex = 4;
            btnCatalogo.Text = "C&atálogo";
            btnCatalogo.UseVisualStyleBackColor = true;
            btnCatalogo.Click += btnCatalogo_Click;
            // 
            // btnTablero
            // 
            btnTablero.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTablero.Location = new Point(240, 180);
            btnTablero.Name = "btnTablero";
            btnTablero.Size = new Size(200, 80);
            btnTablero.TabIndex = 5;
            btnTablero.Text = "&Tablero";
            btnTablero.UseVisualStyleBackColor = true;
            btnTablero.Click += btnTablero_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfiguracion.Location = new Point(460, 180);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(200, 80);
            btnConfiguracion.TabIndex = 6;
            btnConfiguracion.Text = "C&onfiguración";
            btnConfiguracion.UseVisualStyleBackColor = true;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSalir.Location = new Point(460, 290);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(200, 50);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "&Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblIdioma
            // 
            lblIdioma.AutoSize = true;
            lblIdioma.Location = new Point(20, 307);
            lblIdioma.Name = "lblIdioma";
            lblIdioma.Size = new Size(46, 15);
            lblIdioma.TabIndex = 8;
            lblIdioma.Text = "Idioma:";
            // 
            // cmbIdioma
            // 
            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdioma.Items.AddRange(new object[] { "Español", "English" });
            cmbIdioma.Location = new Point(85, 303);
            cmbIdioma.Name = "cmbIdioma";
            cmbIdioma.Size = new Size(135, 23);
            cmbIdioma.TabIndex = 9;
            cmbIdioma.SelectedIndexChanged += cmbIdioma_SelectedIndexChanged;
            // 
            // FormularioPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(680, 360);
            Controls.Add(btnSalir);
            Controls.Add(btnConfiguracion);
            Controls.Add(btnTablero);
            Controls.Add(btnCatalogo);
            Controls.Add(btnOrdenes);
            Controls.Add(btnEquipos);
            Controls.Add(btnClientes);
            Controls.Add(lblTitulo);
            Controls.Add(lblIdioma);
            Controls.Add(cmbIdioma);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormularioPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Soporte tecnico";
            Load += FormularioPrincipal_Load;
            FormClosed += FormularioPrincipal_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnClientes;
        private Button btnEquipos;
        private Button btnOrdenes;
        private Button btnCatalogo;
        private Button btnTablero;
        private Button btnConfiguracion;
        private Button btnSalir;
        private Label lblIdioma;
        private ComboBox cmbIdioma;
    }
}
