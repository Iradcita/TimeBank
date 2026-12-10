namespace TimeBank.Presentacion
{
    partial class FrmExplorarServicios
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            dgvServicios = new DataGridView();
            lblSaldo = new Label();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            btnSolicitar = new Button();
            lblCriterios = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            SuspendLayout();
            //
            // lblBuscar
            //
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(30, 70);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Text = "Buscar";
            //
            // txtBuscar
            //
            txtBuscar.Location = new Point(30, 92);
            txtBuscar.MaxLength = 60;
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Clases o soporte";
            txtBuscar.Size = new Size(500, 23);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(560, 70);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Text = "Categoría";
            //
            // cboCategoria
            //
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Location = new Point(560, 92);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(310, 23);
            cboCategoria.TabIndex = 1;
            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            //
            // dgvServicios
            //
            dgvServicios.Location = new Point(30, 135);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.Size = new Size(840, 300);
            dgvServicios.TabIndex = 2;
            //
            // lblSaldo
            //
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSaldo.Location = new Point(30, 455);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Text = "Tu saldo disponible: 0 h";
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(430, 457);
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "Fecha propuesta";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(540, 453);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 23);
            dtpFecha.TabIndex = 3;
            //
            // btnSolicitar
            //
            btnSolicitar.Location = new Point(710, 447);
            btnSolicitar.Name = "btnSolicitar";
            btnSolicitar.Size = new Size(160, 38);
            btnSolicitar.TabIndex = 4;
            btnSolicitar.Text = "Solicitar";
            btnSolicitar.Click += btnSolicitar_Click;
            //
            // lblCriterios
            //
            lblCriterios.AutoSize = true;
            lblCriterios.ForeColor = Color.DimGray;
            lblCriterios.Location = new Point(30, 500);
            lblCriterios.Name = "lblCriterios";
            lblCriterios.Text = "Compatibilidad = intereses 40% + horario 25% + reputación 20% + saldo 15%. Con saldo insuficiente no se puede solicitar.";
            //
            // FrmExplorarServicios
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 535);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblCategoria);
            Controls.Add(cboCategoria);
            Controls.Add(dgvServicios);
            Controls.Add(lblSaldo);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(btnSolicitar);
            Controls.Add(lblCriterios);
            Name = "FrmExplorarServicios";
            Text = "Explorador de servicios";
            Load += FrmExplorarServicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private DataGridView dgvServicios;
        private Label lblSaldo;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Button btnSolicitar;
        private Label lblCriterios;
    }
}
