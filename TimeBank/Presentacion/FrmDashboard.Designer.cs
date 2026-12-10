namespace TimeBank.Presentacion
{
    partial class FrmDashboard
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
            lblBienvenida = new Label();
            tarjetaSaldo = new TarjetaIndicador();
            tarjetaServicios = new TarjetaIndicador();
            tarjetaSolicitudes = new TarjetaIndicador();
            tarjetaReputacion = new TarjetaIndicador();
            lblActividad = new Label();
            graficoActividad = new GraficoBarras();
            btnExplorar = new Button();
            btnMisServicios = new Button();
            btnSolicitudes = new Button();
            btnBilletera = new Button();
            btnValoraciones = new Button();
            btnCerrarSesion = new Button();
            SuspendLayout();
            //
            // lblBienvenida
            //
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBienvenida.Location = new Point(30, 68);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Text = "Hola";
            //
            // tarjetaSaldo
            //
            tarjetaSaldo.Location = new Point(30, 100);
            tarjetaSaldo.Name = "tarjetaSaldo";
            tarjetaSaldo.Size = new Size(195, 90);
            tarjetaSaldo.Titulo = "Saldo disponible";
            //
            // tarjetaServicios
            //
            tarjetaServicios.Location = new Point(245, 100);
            tarjetaServicios.Name = "tarjetaServicios";
            tarjetaServicios.Size = new Size(195, 90);
            tarjetaServicios.Titulo = "Servicios activos";
            //
            // tarjetaSolicitudes
            //
            tarjetaSolicitudes.Location = new Point(460, 100);
            tarjetaSolicitudes.Name = "tarjetaSolicitudes";
            tarjetaSolicitudes.Size = new Size(195, 90);
            tarjetaSolicitudes.Titulo = "Solicitudes pendientes";
            //
            // tarjetaReputacion
            //
            tarjetaReputacion.Location = new Point(675, 100);
            tarjetaReputacion.Name = "tarjetaReputacion";
            tarjetaReputacion.Size = new Size(195, 90);
            tarjetaReputacion.Titulo = "Reputación";
            //
            // lblActividad
            //
            lblActividad.AutoSize = true;
            lblActividad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblActividad.Location = new Point(30, 207);
            lblActividad.Name = "lblActividad";
            lblActividad.Text = "Actividad mensual (horas intercambiadas)";
            //
            // graficoActividad
            //
            graficoActividad.Location = new Point(30, 235);
            graficoActividad.Name = "graficoActividad";
            graficoActividad.Size = new Size(840, 260);
            //
            // btnExplorar
            //
            btnExplorar.Location = new Point(30, 515);
            btnExplorar.Name = "btnExplorar";
            btnExplorar.Size = new Size(130, 40);
            btnExplorar.TabIndex = 0;
            btnExplorar.Text = "Explorar";
            btnExplorar.Click += btnExplorar_Click;
            //
            // btnMisServicios
            //
            btnMisServicios.Location = new Point(170, 515);
            btnMisServicios.Name = "btnMisServicios";
            btnMisServicios.Size = new Size(130, 40);
            btnMisServicios.TabIndex = 1;
            btnMisServicios.Text = "Mis servicios";
            btnMisServicios.Click += btnMisServicios_Click;
            //
            // btnSolicitudes
            //
            btnSolicitudes.Location = new Point(310, 515);
            btnSolicitudes.Name = "btnSolicitudes";
            btnSolicitudes.Size = new Size(130, 40);
            btnSolicitudes.TabIndex = 2;
            btnSolicitudes.Text = "Solicitudes";
            btnSolicitudes.Click += btnSolicitudes_Click;
            //
            // btnBilletera
            //
            btnBilletera.Location = new Point(450, 515);
            btnBilletera.Name = "btnBilletera";
            btnBilletera.Size = new Size(130, 40);
            btnBilletera.TabIndex = 3;
            btnBilletera.Text = "Billetera";
            btnBilletera.Click += btnBilletera_Click;
            //
            // btnValoraciones
            //
            btnValoraciones.Location = new Point(590, 515);
            btnValoraciones.Name = "btnValoraciones";
            btnValoraciones.Size = new Size(130, 40);
            btnValoraciones.TabIndex = 4;
            btnValoraciones.Text = "Valoraciones";
            btnValoraciones.Click += btnValoraciones_Click;
            //
            // btnCerrarSesion
            //
            btnCerrarSesion.Location = new Point(740, 515);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(130, 40);
            btnCerrarSesion.TabIndex = 5;
            btnCerrarSesion.Tag = "secundario";
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            //
            // FrmDashboard
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 575);
            Controls.Add(lblBienvenida);
            Controls.Add(tarjetaSaldo);
            Controls.Add(tarjetaServicios);
            Controls.Add(tarjetaSolicitudes);
            Controls.Add(tarjetaReputacion);
            Controls.Add(lblActividad);
            Controls.Add(graficoActividad);
            Controls.Add(btnExplorar);
            Controls.Add(btnMisServicios);
            Controls.Add(btnSolicitudes);
            Controls.Add(btnBilletera);
            Controls.Add(btnValoraciones);
            Controls.Add(btnCerrarSesion);
            Name = "FrmDashboard";
            Text = "Menú principal";
            Load += FrmDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private TarjetaIndicador tarjetaSaldo;
        private TarjetaIndicador tarjetaServicios;
        private TarjetaIndicador tarjetaSolicitudes;
        private TarjetaIndicador tarjetaReputacion;
        private Label lblActividad;
        private GraficoBarras graficoActividad;
        private Button btnExplorar;
        private Button btnMisServicios;
        private Button btnSolicitudes;
        private Button btnBilletera;
        private Button btnValoraciones;
        private Button btnCerrarSesion;
    }
}
