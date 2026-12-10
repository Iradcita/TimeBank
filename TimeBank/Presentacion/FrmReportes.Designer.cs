namespace TimeBank.Presentacion
{
    partial class FrmReportes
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
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnGenerar = new Button();
            tarjetaIntercambios = new TarjetaIndicador();
            tarjetaHoras = new TarjetaIndicador();
            tarjetaParticipantes = new TarjetaIndicador();
            tarjetaSatisfaccion = new TarjetaIndicador();
            lblGrafico = new Label();
            graficoCategorias = new GraficoBarras();
            lblDetalle = new Label();
            dgvDetalle = new DataGridView();
            btnExcel = new Button();
            btnJson = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            //
            // lblDesde
            //
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(30, 70);
            lblDesde.Name = "lblDesde";
            lblDesde.Text = "Desde";
            //
            // dtpDesde
            //
            dtpDesde.CustomFormat = "dd/MM/yyyy";
            dtpDesde.Format = DateTimePickerFormat.Custom;
            dtpDesde.Location = new Point(30, 92);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(150, 23);
            dtpDesde.TabIndex = 0;
            //
            // lblHasta
            //
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(200, 70);
            lblHasta.Name = "lblHasta";
            lblHasta.Text = "Hasta";
            //
            // dtpHasta
            //
            dtpHasta.CustomFormat = "dd/MM/yyyy";
            dtpHasta.Format = DateTimePickerFormat.Custom;
            dtpHasta.Location = new Point(200, 92);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(150, 23);
            dtpHasta.TabIndex = 1;
            //
            // btnGenerar
            //
            btnGenerar.Location = new Point(370, 86);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(130, 34);
            btnGenerar.TabIndex = 2;
            btnGenerar.Text = "Generar";
            btnGenerar.Click += btnGenerar_Click;
            //
            // tarjetaIntercambios
            //
            tarjetaIntercambios.Location = new Point(30, 135);
            tarjetaIntercambios.Name = "tarjetaIntercambios";
            tarjetaIntercambios.Size = new Size(195, 90);
            tarjetaIntercambios.Titulo = "Intercambios";
            //
            // tarjetaHoras
            //
            tarjetaHoras.Location = new Point(245, 135);
            tarjetaHoras.Name = "tarjetaHoras";
            tarjetaHoras.Size = new Size(195, 90);
            tarjetaHoras.Titulo = "Horas compartidas";
            //
            // tarjetaParticipantes
            //
            tarjetaParticipantes.Location = new Point(460, 135);
            tarjetaParticipantes.Name = "tarjetaParticipantes";
            tarjetaParticipantes.Size = new Size(195, 90);
            tarjetaParticipantes.Titulo = "Usuarios participantes";
            //
            // tarjetaSatisfaccion
            //
            tarjetaSatisfaccion.Location = new Point(675, 135);
            tarjetaSatisfaccion.Name = "tarjetaSatisfaccion";
            tarjetaSatisfaccion.Size = new Size(195, 90);
            tarjetaSatisfaccion.Titulo = "Satisfacción promedio";
            //
            // lblGrafico
            //
            lblGrafico.AutoSize = true;
            lblGrafico.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGrafico.Location = new Point(30, 240);
            lblGrafico.Name = "lblGrafico";
            lblGrafico.Text = "Horas compartidas por categoría";
            //
            // graficoCategorias
            //
            graficoCategorias.Location = new Point(30, 268);
            graficoCategorias.Name = "graficoCategorias";
            graficoCategorias.Size = new Size(360, 300);
            //
            // lblDetalle
            //
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetalle.Location = new Point(410, 240);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Text = "Intercambios completados";
            //
            // dgvDetalle
            //
            dgvDetalle.Location = new Point(410, 268);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.Size = new Size(460, 300);
            dgvDetalle.TabIndex = 3;
            //
            // btnExcel
            //
            btnExcel.Location = new Point(410, 583);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(225, 40);
            btnExcel.TabIndex = 4;
            btnExcel.Text = "Exportar a Excel";
            btnExcel.Click += btnExcel_Click;
            //
            // btnJson
            //
            btnJson.Location = new Point(645, 583);
            btnJson.Name = "btnJson";
            btnJson.Size = new Size(225, 40);
            btnJson.TabIndex = 5;
            btnJson.Text = "Exportar JSON";
            btnJson.Click += btnJson_Click;
            //
            // FrmReportes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 640);
            Controls.Add(lblDesde);
            Controls.Add(dtpDesde);
            Controls.Add(lblHasta);
            Controls.Add(dtpHasta);
            Controls.Add(btnGenerar);
            Controls.Add(tarjetaIntercambios);
            Controls.Add(tarjetaHoras);
            Controls.Add(tarjetaParticipantes);
            Controls.Add(tarjetaSatisfaccion);
            Controls.Add(lblGrafico);
            Controls.Add(graficoCategorias);
            Controls.Add(lblDetalle);
            Controls.Add(dgvDetalle);
            Controls.Add(btnExcel);
            Controls.Add(btnJson);
            Name = "FrmReportes";
            Text = "Reportes e impacto social";
            Load += FrmReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnGenerar;
        private TarjetaIndicador tarjetaIntercambios;
        private TarjetaIndicador tarjetaHoras;
        private TarjetaIndicador tarjetaParticipantes;
        private TarjetaIndicador tarjetaSatisfaccion;
        private Label lblGrafico;
        private GraficoBarras graficoCategorias;
        private Label lblDetalle;
        private DataGridView dgvDetalle;
        private Button btnExcel;
        private Button btnJson;
    }
}
