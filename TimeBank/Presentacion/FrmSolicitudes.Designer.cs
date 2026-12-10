namespace TimeBank.Presentacion
{
    partial class FrmSolicitudes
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
            rbRecibidas = new RadioButton();
            rbEnviadas = new RadioButton();
            dgvSolicitudes = new DataGridView();
            btnAceptar = new Button();
            btnRechazar = new Button();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            lblFlujo = new Label();
            lblAyuda = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
            SuspendLayout();
            //
            // rbRecibidas
            //
            rbRecibidas.AutoSize = true;
            rbRecibidas.Checked = true;
            rbRecibidas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            rbRecibidas.ForeColor = Color.FromArgb(25, 140, 130);
            rbRecibidas.Location = new Point(30, 70);
            rbRecibidas.Name = "rbRecibidas";
            rbRecibidas.TabIndex = 0;
            rbRecibidas.TabStop = true;
            rbRecibidas.Text = "Recibidas";
            rbRecibidas.CheckedChanged += rbRecibidas_CheckedChanged;
            //
            // rbEnviadas
            //
            rbEnviadas.AutoSize = true;
            rbEnviadas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            rbEnviadas.ForeColor = Color.FromArgb(25, 140, 130);
            rbEnviadas.Location = new Point(150, 70);
            rbEnviadas.Name = "rbEnviadas";
            rbEnviadas.TabIndex = 1;
            rbEnviadas.Text = "Enviadas";
            rbEnviadas.CheckedChanged += rbEnviadas_CheckedChanged;
            //
            // dgvSolicitudes
            //
            dgvSolicitudes.Location = new Point(30, 105);
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.Size = new Size(840, 280);
            dgvSolicitudes.TabIndex = 2;
            //
            // btnAceptar
            //
            btnAceptar.Location = new Point(30, 400);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(195, 40);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.Click += btnAceptar_Click;
            //
            // btnRechazar
            //
            btnRechazar.Location = new Point(245, 400);
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(195, 40);
            btnRechazar.TabIndex = 4;
            btnRechazar.Text = "Rechazar";
            btnRechazar.Click += btnRechazar_Click;
            //
            // btnConfirmar
            //
            btnConfirmar.Location = new Point(460, 400);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(195, 40);
            btnConfirmar.TabIndex = 5;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.Click += btnConfirmar_Click;
            //
            // btnCancelar
            //
            btnCancelar.Location = new Point(675, 400);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(195, 40);
            btnCancelar.TabIndex = 6;
            btnCancelar.Tag = "secundario";
            btnCancelar.Text = "Cancelar solicitud";
            btnCancelar.Click += btnCancelar_Click;
            //
            // lblFlujo
            //
            lblFlujo.AutoSize = true;
            lblFlujo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFlujo.ForeColor = Color.FromArgb(25, 140, 130);
            lblFlujo.Location = new Point(30, 460);
            lblFlujo.Name = "lblFlujo";
            lblFlujo.Text = "Pendiente  >  Aceptada  >  Por confirmar  >  Completada";
            //
            // lblAyuda
            //
            lblAyuda.ForeColor = Color.DimGray;
            lblAyuda.Location = new Point(30, 490);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(840, 40);
            lblAyuda.Text = "El proveedor acepta o rechaza. Al aceptar se reservan las horas del solicitante. Cuando ambas partes confirman, las horas se transfieren. Cancelar una solicitud aceptada libera la reserva.";
            //
            // FrmSolicitudes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 545);
            Controls.Add(rbRecibidas);
            Controls.Add(rbEnviadas);
            Controls.Add(dgvSolicitudes);
            Controls.Add(btnAceptar);
            Controls.Add(btnRechazar);
            Controls.Add(btnConfirmar);
            Controls.Add(btnCancelar);
            Controls.Add(lblFlujo);
            Controls.Add(lblAyuda);
            Name = "FrmSolicitudes";
            Text = "Solicitudes de intercambio";
            Load += FrmSolicitudes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbRecibidas;
        private RadioButton rbEnviadas;
        private DataGridView dgvSolicitudes;
        private Button btnAceptar;
        private Button btnRechazar;
        private Button btnConfirmar;
        private Button btnCancelar;
        private Label lblFlujo;
        private Label lblAyuda;
    }
}
