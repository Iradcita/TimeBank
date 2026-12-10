namespace TimeBank.Presentacion
{
    partial class FrmBilletera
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
            pnlSaldo = new Panel();
            lblSaldoTitulo = new Label();
            lblSaldo = new Label();
            lblDetalle = new Label();
            lblReservadas = new Label();
            dgvMovimientos = new DataGridView();
            lblNota = new Label();
            pnlSaldo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();
            //
            // pnlSaldo
            //
            pnlSaldo.BackColor = Color.FromArgb(24, 52, 74);
            pnlSaldo.Controls.Add(lblSaldoTitulo);
            pnlSaldo.Controls.Add(lblSaldo);
            pnlSaldo.Controls.Add(lblDetalle);
            pnlSaldo.Controls.Add(lblReservadas);
            pnlSaldo.Location = new Point(30, 75);
            pnlSaldo.Name = "pnlSaldo";
            pnlSaldo.Size = new Size(700, 115);
            //
            // lblSaldoTitulo
            //
            lblSaldoTitulo.AutoSize = true;
            lblSaldoTitulo.Font = new Font("Segoe UI", 11F);
            lblSaldoTitulo.ForeColor = Color.White;
            lblSaldoTitulo.Location = new Point(20, 15);
            lblSaldoTitulo.Name = "lblSaldoTitulo";
            lblSaldoTitulo.Text = "Saldo disponible";
            //
            // lblSaldo
            //
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblSaldo.ForeColor = Color.White;
            lblSaldo.Location = new Point(16, 40);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Text = "0 horas";
            //
            // lblDetalle
            //
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 11F);
            lblDetalle.ForeColor = Color.White;
            lblDetalle.Location = new Point(380, 40);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Text = "Ganadas: 0 h   |   Usadas: 0 h";
            //
            // lblReservadas
            //
            lblReservadas.AutoSize = true;
            lblReservadas.Font = new Font("Segoe UI", 11F);
            lblReservadas.ForeColor = Color.White;
            lblReservadas.Location = new Point(380, 68);
            lblReservadas.Name = "lblReservadas";
            lblReservadas.Text = "Reservadas: 0 h";
            //
            // dgvMovimientos
            //
            dgvMovimientos.Location = new Point(30, 205);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.Size = new Size(700, 300);
            dgvMovimientos.TabIndex = 0;
            //
            // lblNota
            //
            lblNota.AutoSize = true;
            lblNota.ForeColor = Color.DimGray;
            lblNota.Location = new Point(30, 515);
            lblNota.Name = "lblNota";
            lblNota.Text = "Los créditos representan horas de servicio, no dinero real. Las horas reservadas pertenecen a intercambios aceptados.";
            //
            // FrmBilletera
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 545);
            Controls.Add(pnlSaldo);
            Controls.Add(dgvMovimientos);
            Controls.Add(lblNota);
            Name = "FrmBilletera";
            Text = "Billetera virtual";
            Load += FrmBilletera_Load;
            pnlSaldo.ResumeLayout(false);
            pnlSaldo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSaldo;
        private Label lblSaldoTitulo;
        private Label lblSaldo;
        private Label lblDetalle;
        private Label lblReservadas;
        private DataGridView dgvMovimientos;
        private Label lblNota;
    }
}
