namespace TimeBank.Presentacion
{
    partial class FrmValoraciones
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
            pnlCalificar = new Panel();
            lblCalificar = new Label();
            lblServicio = new Label();
            cboPendientes = new ComboBox();
            rb1 = new RadioButton();
            rb2 = new RadioButton();
            rb3 = new RadioButton();
            rb4 = new RadioButton();
            rb5 = new RadioButton();
            lblComentario = new Label();
            txtComentario = new TextBox();
            btnEnviar = new Button();
            lblRecibidas = new Label();
            lblPromedio = new Label();
            dgvRecibidas = new DataGridView();
            pnlCalificar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecibidas).BeginInit();
            SuspendLayout();
            //
            // pnlCalificar
            //
            pnlCalificar.BackColor = Color.White;
            pnlCalificar.Controls.Add(lblCalificar);
            pnlCalificar.Controls.Add(lblServicio);
            pnlCalificar.Controls.Add(cboPendientes);
            pnlCalificar.Controls.Add(rb1);
            pnlCalificar.Controls.Add(rb2);
            pnlCalificar.Controls.Add(rb3);
            pnlCalificar.Controls.Add(rb4);
            pnlCalificar.Controls.Add(rb5);
            pnlCalificar.Controls.Add(lblComentario);
            pnlCalificar.Controls.Add(txtComentario);
            pnlCalificar.Controls.Add(btnEnviar);
            pnlCalificar.Location = new Point(30, 75);
            pnlCalificar.Name = "pnlCalificar";
            pnlCalificar.Size = new Size(740, 265);
            //
            // lblCalificar
            //
            lblCalificar.AutoSize = true;
            lblCalificar.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCalificar.Location = new Point(20, 12);
            lblCalificar.Name = "lblCalificar";
            lblCalificar.Text = "Calificar servicio recibido";
            //
            // lblServicio
            //
            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(20, 52);
            lblServicio.Name = "lblServicio";
            lblServicio.Text = "Intercambio completado";
            //
            // cboPendientes
            //
            cboPendientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPendientes.Location = new Point(20, 74);
            cboPendientes.Name = "cboPendientes";
            cboPendientes.Size = new Size(500, 23);
            cboPendientes.TabIndex = 0;
            //
            // rb1
            //
            rb1.Appearance = Appearance.Button;
            rb1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            rb1.ForeColor = Color.FromArgb(25, 140, 130);
            rb1.Location = new Point(20, 112);
            rb1.Name = "rb1";
            rb1.Size = new Size(50, 40);
            rb1.TabIndex = 1;
            rb1.Text = "1";
            rb1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // rb2
            //
            rb2.Appearance = Appearance.Button;
            rb2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            rb2.ForeColor = Color.FromArgb(25, 140, 130);
            rb2.Location = new Point(80, 112);
            rb2.Name = "rb2";
            rb2.Size = new Size(50, 40);
            rb2.TabIndex = 2;
            rb2.Text = "2";
            rb2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // rb3
            //
            rb3.Appearance = Appearance.Button;
            rb3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            rb3.ForeColor = Color.FromArgb(25, 140, 130);
            rb3.Location = new Point(140, 112);
            rb3.Name = "rb3";
            rb3.Size = new Size(50, 40);
            rb3.TabIndex = 3;
            rb3.Text = "3";
            rb3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // rb4
            //
            rb4.Appearance = Appearance.Button;
            rb4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            rb4.ForeColor = Color.FromArgb(25, 140, 130);
            rb4.Location = new Point(200, 112);
            rb4.Name = "rb4";
            rb4.Size = new Size(50, 40);
            rb4.TabIndex = 4;
            rb4.Text = "4";
            rb4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // rb5
            //
            rb5.Appearance = Appearance.Button;
            rb5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            rb5.ForeColor = Color.FromArgb(25, 140, 130);
            rb5.Location = new Point(260, 112);
            rb5.Name = "rb5";
            rb5.Size = new Size(50, 40);
            rb5.TabIndex = 5;
            rb5.Text = "5";
            rb5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblComentario
            //
            lblComentario.AutoSize = true;
            lblComentario.Location = new Point(20, 165);
            lblComentario.Name = "lblComentario";
            lblComentario.Text = "Comentario (opcional)";
            //
            // txtComentario
            //
            txtComentario.Location = new Point(20, 187);
            txtComentario.MaxLength = 200;
            txtComentario.Name = "txtComentario";
            txtComentario.PlaceholderText = "Excelente servicio, muy buena explicación.";
            txtComentario.Size = new Size(700, 23);
            txtComentario.TabIndex = 6;
            //
            // btnEnviar
            //
            btnEnviar.Location = new Point(20, 220);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(250, 36);
            btnEnviar.TabIndex = 7;
            btnEnviar.Text = "Enviar valoración";
            btnEnviar.Click += btnEnviar_Click;
            //
            // lblRecibidas
            //
            lblRecibidas.AutoSize = true;
            lblRecibidas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecibidas.Location = new Point(30, 355);
            lblRecibidas.Name = "lblRecibidas";
            lblRecibidas.Text = "Valoraciones que recibiste";
            //
            // lblPromedio
            //
            lblPromedio.AutoSize = true;
            lblPromedio.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPromedio.ForeColor = Color.FromArgb(25, 140, 130);
            lblPromedio.Location = new Point(400, 355);
            lblPromedio.Name = "lblPromedio";
            lblPromedio.Text = "Promedio";
            //
            // dgvRecibidas
            //
            dgvRecibidas.Location = new Point(30, 385);
            dgvRecibidas.Name = "dgvRecibidas";
            dgvRecibidas.Size = new Size(740, 190);
            dgvRecibidas.TabIndex = 8;
            //
            // FrmValoraciones
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(pnlCalificar);
            Controls.Add(lblRecibidas);
            Controls.Add(lblPromedio);
            Controls.Add(dgvRecibidas);
            Name = "FrmValoraciones";
            Text = "Valoraciones y reputación";
            Load += FrmValoraciones_Load;
            pnlCalificar.ResumeLayout(false);
            pnlCalificar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecibidas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCalificar;
        private Label lblCalificar;
        private Label lblServicio;
        private ComboBox cboPendientes;
        private RadioButton rb1;
        private RadioButton rb2;
        private RadioButton rb3;
        private RadioButton rb4;
        private RadioButton rb5;
        private Label lblComentario;
        private TextBox txtComentario;
        private Button btnEnviar;
        private Label lblRecibidas;
        private Label lblPromedio;
        private DataGridView dgvRecibidas;
    }
}
