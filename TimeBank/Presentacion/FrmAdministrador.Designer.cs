namespace TimeBank.Presentacion
{
    partial class FrmAdministrador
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
            tarjetaUsuarios = new TarjetaIndicador();
            tarjetaServicios = new TarjetaIndicador();
            tarjetaIntercambios = new TarjetaIndicador();
            tarjetaHoras = new TarjetaIndicador();
            tabAdmin = new TabControl();
            tabUsuarios = new TabPage();
            dgvUsuarios = new DataGridView();
            btnBloquear = new Button();
            tabCategorias = new TabPage();
            dgvCategorias = new DataGridView();
            lblCategoria = new Label();
            txtCategoria = new TextBox();
            btnAgregarCategoria = new Button();
            btnEditarCategoria = new Button();
            btnEliminarCategoria = new Button();
            tabIntercambios = new TabPage();
            dgvIntercambios = new DataGridView();
            btnCancelarIntercambio = new Button();
            tabBitacora = new TabPage();
            dgvBitacora = new DataGridView();
            btnReportes = new Button();
            btnActualizar = new Button();
            btnCerrarSesion = new Button();
            tabAdmin.SuspendLayout();
            tabUsuarios.SuspendLayout();
            tabCategorias.SuspendLayout();
            tabIntercambios.SuspendLayout();
            tabBitacora.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvIntercambios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).BeginInit();
            SuspendLayout();
            //
            // tarjetaUsuarios
            //
            tarjetaUsuarios.Location = new Point(30, 75);
            tarjetaUsuarios.Name = "tarjetaUsuarios";
            tarjetaUsuarios.Size = new Size(210, 90);
            tarjetaUsuarios.Titulo = "Usuarios";
            //
            // tarjetaServicios
            //
            tarjetaServicios.Location = new Point(260, 75);
            tarjetaServicios.Name = "tarjetaServicios";
            tarjetaServicios.Size = new Size(210, 90);
            tarjetaServicios.Titulo = "Servicios activos";
            //
            // tarjetaIntercambios
            //
            tarjetaIntercambios.Location = new Point(490, 75);
            tarjetaIntercambios.Name = "tarjetaIntercambios";
            tarjetaIntercambios.Size = new Size(210, 90);
            tarjetaIntercambios.Titulo = "Intercambios completados";
            //
            // tarjetaHoras
            //
            tarjetaHoras.Location = new Point(720, 75);
            tarjetaHoras.Name = "tarjetaHoras";
            tarjetaHoras.Size = new Size(210, 90);
            tarjetaHoras.Titulo = "Horas compartidas";
            //
            // tabAdmin
            //
            tabAdmin.Controls.Add(tabUsuarios);
            tabAdmin.Controls.Add(tabCategorias);
            tabAdmin.Controls.Add(tabIntercambios);
            tabAdmin.Controls.Add(tabBitacora);
            tabAdmin.Font = new Font("Segoe UI", 10F);
            tabAdmin.Location = new Point(30, 180);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(900, 390);
            tabAdmin.TabIndex = 0;
            //
            // tabUsuarios
            //
            tabUsuarios.Controls.Add(dgvUsuarios);
            tabUsuarios.Controls.Add(btnBloquear);
            tabUsuarios.Location = new Point(4, 26);
            tabUsuarios.Name = "tabUsuarios";
            tabUsuarios.Size = new Size(892, 360);
            tabUsuarios.Text = "Administrar usuarios";
            tabUsuarios.UseVisualStyleBackColor = true;
            //
            // dgvUsuarios
            //
            dgvUsuarios.Location = new Point(10, 10);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Size = new Size(872, 290);
            dgvUsuarios.TabIndex = 0;
            //
            // btnBloquear
            //
            btnBloquear.Location = new Point(10, 312);
            btnBloquear.Name = "btnBloquear";
            btnBloquear.Size = new Size(240, 36);
            btnBloquear.TabIndex = 1;
            btnBloquear.Text = "Bloquear / desbloquear";
            btnBloquear.Click += btnBloquear_Click;
            //
            // tabCategorias
            //
            tabCategorias.Controls.Add(dgvCategorias);
            tabCategorias.Controls.Add(lblCategoria);
            tabCategorias.Controls.Add(txtCategoria);
            tabCategorias.Controls.Add(btnAgregarCategoria);
            tabCategorias.Controls.Add(btnEditarCategoria);
            tabCategorias.Controls.Add(btnEliminarCategoria);
            tabCategorias.Location = new Point(4, 26);
            tabCategorias.Name = "tabCategorias";
            tabCategorias.Size = new Size(892, 360);
            tabCategorias.Text = "Administrar categorías";
            tabCategorias.UseVisualStyleBackColor = true;
            //
            // dgvCategorias
            //
            dgvCategorias.Location = new Point(10, 10);
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.Size = new Size(420, 338);
            dgvCategorias.TabIndex = 0;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(460, 10);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Text = "Nombre de la categoría";
            //
            // txtCategoria
            //
            txtCategoria.Location = new Point(460, 34);
            txtCategoria.MaxLength = 50;
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(305, 25);
            txtCategoria.TabIndex = 1;
            //
            // btnAgregarCategoria
            //
            btnAgregarCategoria.Location = new Point(460, 75);
            btnAgregarCategoria.Name = "btnAgregarCategoria";
            btnAgregarCategoria.Size = new Size(145, 36);
            btnAgregarCategoria.TabIndex = 2;
            btnAgregarCategoria.Text = "Agregar";
            btnAgregarCategoria.Click += btnAgregarCategoria_Click;
            //
            // btnEditarCategoria
            //
            btnEditarCategoria.Location = new Point(620, 75);
            btnEditarCategoria.Name = "btnEditarCategoria";
            btnEditarCategoria.Size = new Size(145, 36);
            btnEditarCategoria.TabIndex = 3;
            btnEditarCategoria.Text = "Actualizar";
            btnEditarCategoria.Click += btnEditarCategoria_Click;
            //
            // btnEliminarCategoria
            //
            btnEliminarCategoria.Location = new Point(460, 120);
            btnEliminarCategoria.Name = "btnEliminarCategoria";
            btnEliminarCategoria.Size = new Size(145, 36);
            btnEliminarCategoria.TabIndex = 4;
            btnEliminarCategoria.Tag = "secundario";
            btnEliminarCategoria.Text = "Eliminar";
            btnEliminarCategoria.Click += btnEliminarCategoria_Click;
            //
            // tabIntercambios
            //
            tabIntercambios.Controls.Add(dgvIntercambios);
            tabIntercambios.Controls.Add(btnCancelarIntercambio);
            tabIntercambios.Location = new Point(4, 26);
            tabIntercambios.Name = "tabIntercambios";
            tabIntercambios.Size = new Size(892, 360);
            tabIntercambios.Text = "Supervisar intercambios";
            tabIntercambios.UseVisualStyleBackColor = true;
            //
            // dgvIntercambios
            //
            dgvIntercambios.Location = new Point(10, 10);
            dgvIntercambios.Name = "dgvIntercambios";
            dgvIntercambios.Size = new Size(872, 290);
            dgvIntercambios.TabIndex = 0;
            //
            // btnCancelarIntercambio
            //
            btnCancelarIntercambio.Location = new Point(10, 312);
            btnCancelarIntercambio.Name = "btnCancelarIntercambio";
            btnCancelarIntercambio.Size = new Size(240, 36);
            btnCancelarIntercambio.TabIndex = 1;
            btnCancelarIntercambio.Tag = "secundario";
            btnCancelarIntercambio.Text = "Cancelar intercambio";
            btnCancelarIntercambio.Click += btnCancelarIntercambio_Click;
            //
            // tabBitacora
            //
            tabBitacora.Controls.Add(dgvBitacora);
            tabBitacora.Location = new Point(4, 26);
            tabBitacora.Name = "tabBitacora";
            tabBitacora.Size = new Size(892, 360);
            tabBitacora.Text = "Consultar bitácora";
            tabBitacora.UseVisualStyleBackColor = true;
            //
            // dgvBitacora
            //
            dgvBitacora.Location = new Point(10, 10);
            dgvBitacora.Name = "dgvBitacora";
            dgvBitacora.Size = new Size(872, 338);
            dgvBitacora.TabIndex = 0;
            //
            // btnReportes
            //
            btnReportes.Location = new Point(30, 585);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(200, 40);
            btnReportes.TabIndex = 1;
            btnReportes.Text = "Generar reportes";
            btnReportes.Click += btnReportes_Click;
            //
            // btnActualizar
            //
            btnActualizar.Location = new Point(245, 585);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.TabIndex = 2;
            btnActualizar.Tag = "secundario";
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += btnActualizar_Click;
            //
            // btnCerrarSesion
            //
            btnCerrarSesion.Location = new Point(780, 585);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(150, 40);
            btnCerrarSesion.TabIndex = 3;
            btnCerrarSesion.Tag = "secundario";
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            //
            // FrmAdministrador
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 645);
            Controls.Add(tarjetaUsuarios);
            Controls.Add(tarjetaServicios);
            Controls.Add(tarjetaIntercambios);
            Controls.Add(tarjetaHoras);
            Controls.Add(tabAdmin);
            Controls.Add(btnReportes);
            Controls.Add(btnActualizar);
            Controls.Add(btnCerrarSesion);
            Name = "FrmAdministrador";
            Text = "Panel de administración";
            Load += FrmAdministrador_Load;
            tabAdmin.ResumeLayout(false);
            tabUsuarios.ResumeLayout(false);
            tabCategorias.ResumeLayout(false);
            tabCategorias.PerformLayout();
            tabIntercambios.ResumeLayout(false);
            tabBitacora.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvIntercambios).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TarjetaIndicador tarjetaUsuarios;
        private TarjetaIndicador tarjetaServicios;
        private TarjetaIndicador tarjetaIntercambios;
        private TarjetaIndicador tarjetaHoras;
        private TabControl tabAdmin;
        private TabPage tabUsuarios;
        private DataGridView dgvUsuarios;
        private Button btnBloquear;
        private TabPage tabCategorias;
        private DataGridView dgvCategorias;
        private Label lblCategoria;
        private TextBox txtCategoria;
        private Button btnAgregarCategoria;
        private Button btnEditarCategoria;
        private Button btnEliminarCategoria;
        private TabPage tabIntercambios;
        private DataGridView dgvIntercambios;
        private Button btnCancelarIntercambio;
        private TabPage tabBitacora;
        private DataGridView dgvBitacora;
        private Button btnReportes;
        private Button btnActualizar;
        private Button btnCerrarSesion;
    }
}
