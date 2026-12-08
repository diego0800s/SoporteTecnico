namespace SoporteTecnico.Formularios
{
    partial class FormularioTablero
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
            lblLeyenda = new Label();
            dgvTablero = new DataGridView();
            pnlDetalle = new Panel();
            lblTituloDetalle = new Label();
            lblDetOrden = new Label();
            lblDetCliente = new Label();
            lblDetTecnico = new Label();
            lblDetFecha = new Label();
            lblDetTipo = new Label();
            lblDetEstatus = new Label();
            lblDetDiagnostico = new Label();
            lblDetServicios = new Label();
            lstServicios = new ListBox();
            lblDetTotal = new Label();
            cmbNuevoEstatus = new ComboBox();
            btnCambiarEstatus = new Button();
            btnActualizar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTablero).BeginInit();
            pnlDetalle.SuspendLayout();
            SuspendLayout();
            // 
            // lblLeyenda
            // 
            lblLeyenda.AutoSize = true;
            lblLeyenda.Location = new Point(12, 12);
            lblLeyenda.Text = "Rojo: Express (urgente)    Amarillo: Pendiente    Azul: En Proceso";
            lblLeyenda.Name = "lblLeyenda";
            lblLeyenda.TabIndex = 0;
            // 
            // dgvTablero
            // 
            dgvTablero.AllowUserToAddRows = false;
            dgvTablero.AllowUserToDeleteRows = false;
            dgvTablero.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTablero.BackgroundColor = Color.White;
            dgvTablero.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTablero.Location = new Point(12, 35);
            dgvTablero.Size = new Size(620, 470);
            dgvTablero.MultiSelect = false;
            dgvTablero.ReadOnly = true;
            dgvTablero.RowHeadersVisible = false;
            dgvTablero.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTablero.Name = "dgvTablero";
            dgvTablero.TabIndex = 1;
            dgvTablero.DataBindingComplete += dgvTablero_DataBindingComplete;
            dgvTablero.SelectionChanged += dgvTablero_SelectionChanged;
            // 
            // pnlDetalle
            // 
            pnlDetalle.BackColor = Color.White;
            pnlDetalle.BorderStyle = BorderStyle.FixedSingle;
            pnlDetalle.Location = new Point(650, 35);
            pnlDetalle.Size = new Size(335, 470);
            pnlDetalle.Name = "pnlDetalle";
            pnlDetalle.TabIndex = 2;
            // 
            // lblTituloDetalle
            // 
            lblTituloDetalle.AutoSize = true;
            lblTituloDetalle.Location = new Point(10, 10);
            lblTituloDetalle.Text = "Detalle de la orden";
            lblTituloDetalle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloDetalle.Name = "lblTituloDetalle";
            lblTituloDetalle.TabIndex = 3;
            pnlDetalle.Controls.Add(lblTituloDetalle);
            // 
            // lblDetOrden
            // 
            lblDetOrden.AutoSize = true;
            lblDetOrden.Location = new Point(10, 40);
            lblDetOrden.Text = "Orden: -";
            lblDetOrden.Name = "lblDetOrden";
            lblDetOrden.TabIndex = 4;
            pnlDetalle.Controls.Add(lblDetOrden);
            // 
            // lblDetCliente
            // 
            lblDetCliente.AutoSize = true;
            lblDetCliente.Location = new Point(10, 65);
            lblDetCliente.Text = "Cliente: -";
            lblDetCliente.Name = "lblDetCliente";
            lblDetCliente.TabIndex = 5;
            pnlDetalle.Controls.Add(lblDetCliente);
            // 
            // lblDetTecnico
            // 
            lblDetTecnico.AutoSize = true;
            lblDetTecnico.Location = new Point(10, 90);
            lblDetTecnico.Text = "Técnico: -";
            lblDetTecnico.Name = "lblDetTecnico";
            lblDetTecnico.TabIndex = 6;
            pnlDetalle.Controls.Add(lblDetTecnico);
            // 
            // lblDetFecha
            // 
            lblDetFecha.AutoSize = true;
            lblDetFecha.Location = new Point(10, 115);
            lblDetFecha.Text = "Fecha: -";
            lblDetFecha.Name = "lblDetFecha";
            lblDetFecha.TabIndex = 7;
            pnlDetalle.Controls.Add(lblDetFecha);
            // 
            // lblDetTipo
            // 
            lblDetTipo.AutoSize = true;
            lblDetTipo.Location = new Point(10, 140);
            lblDetTipo.Text = "Tipo: -";
            lblDetTipo.Name = "lblDetTipo";
            lblDetTipo.TabIndex = 8;
            pnlDetalle.Controls.Add(lblDetTipo);
            // 
            // lblDetEstatus
            // 
            lblDetEstatus.AutoSize = true;
            lblDetEstatus.Location = new Point(10, 165);
            lblDetEstatus.Text = "Estatus: -";
            lblDetEstatus.Name = "lblDetEstatus";
            lblDetEstatus.TabIndex = 9;
            pnlDetalle.Controls.Add(lblDetEstatus);
            // 
            // lblDetDiagnostico
            // 
            lblDetDiagnostico.Location = new Point(10, 190);
            lblDetDiagnostico.Size = new Size(310, 45);
            lblDetDiagnostico.Text = "Diagnóstico: -";
            lblDetDiagnostico.Name = "lblDetDiagnostico";
            lblDetDiagnostico.TabIndex = 10;
            pnlDetalle.Controls.Add(lblDetDiagnostico);
            // 
            // lblDetServicios
            // 
            lblDetServicios.AutoSize = true;
            lblDetServicios.Location = new Point(10, 240);
            lblDetServicios.Text = "Servicios:";
            lblDetServicios.Name = "lblDetServicios";
            lblDetServicios.TabIndex = 11;
            pnlDetalle.Controls.Add(lblDetServicios);
            // 
            // lstServicios
            // 
            lstServicios.ItemHeight = 15;
            lstServicios.Location = new Point(10, 260);
            lstServicios.Size = new Size(310, 109);
            lstServicios.Name = "lstServicios";
            lstServicios.TabIndex = 12;
            pnlDetalle.Controls.Add(lstServicios);
            // 
            // lblDetTotal
            // 
            lblDetTotal.AutoSize = true;
            lblDetTotal.Location = new Point(10, 380);
            lblDetTotal.Text = "Total: $0.00";
            lblDetTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetTotal.Name = "lblDetTotal";
            lblDetTotal.TabIndex = 13;
            pnlDetalle.Controls.Add(lblDetTotal);
            // 
            // cmbNuevoEstatus
            // 
            cmbNuevoEstatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNuevoEstatus.Location = new Point(10, 422);
            cmbNuevoEstatus.Size = new Size(170, 23);
            cmbNuevoEstatus.Name = "cmbNuevoEstatus";
            cmbNuevoEstatus.TabIndex = 14;
            pnlDetalle.Controls.Add(cmbNuevoEstatus);
            // 
            // btnCambiarEstatus
            // 
            btnCambiarEstatus.Location = new Point(190, 415);
            btnCambiarEstatus.Size = new Size(130, 35);
            btnCambiarEstatus.Text = "&Cambiar estatus";
            btnCambiarEstatus.UseVisualStyleBackColor = true;
            btnCambiarEstatus.Name = "btnCambiarEstatus";
            btnCambiarEstatus.TabIndex = 15;
            btnCambiarEstatus.Click += btnCambiarEstatus_Click;
            pnlDetalle.Controls.Add(btnCambiarEstatus);
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(12, 515);
            btnActualizar.Size = new Size(115, 35);
            btnActualizar.Text = "&Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Name = "btnActualizar";
            btnActualizar.TabIndex = 16;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(870, 515);
            btnSalir.Size = new Size(115, 35);
            btnSalir.Text = "&Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Name = "btnSalir";
            btnSalir.TabIndex = 17;
            btnSalir.Click += btnSalir_Click;
            // 
            // FormularioTablero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1000, 565);
            Controls.Add(btnSalir);
            Controls.Add(btnActualizar);
            Controls.Add(pnlDetalle);
            Controls.Add(dgvTablero);
            Controls.Add(lblLeyenda);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormularioTablero";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tablero de órdenes activas";
            Load += FormularioTablero_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTablero).EndInit();
            pnlDetalle.ResumeLayout(false);
            pnlDetalle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLeyenda;
        private DataGridView dgvTablero;
        private Panel pnlDetalle;
        private Label lblTituloDetalle;
        private Label lblDetOrden;
        private Label lblDetCliente;
        private Label lblDetTecnico;
        private Label lblDetFecha;
        private Label lblDetTipo;
        private Label lblDetEstatus;
        private Label lblDetDiagnostico;
        private Label lblDetServicios;
        private ListBox lstServicios;
        private Label lblDetTotal;
        private ComboBox cmbNuevoEstatus;
        private Button btnCambiarEstatus;
        private Button btnActualizar;
        private Button btnSalir;
    }
}
