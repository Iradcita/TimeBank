namespace TimeBank.Presentacion
{
    partial class FrmServicios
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
            dgvServicios = new DataGridView();
            lblModo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblHoras = new Label();
            nudHoras = new NumericUpDown();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblModalidad = new Label();
            cboModalidad = new ComboBox();
            lblDisponibilidad = new Label();
            cboDisponibilidad = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActivar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHoras).BeginInit();
            SuspendLayout();
            //
            // dgvServicios
            //
            dgvServicios.Location = new Point(30, 75);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.Size = new Size(840, 220);
            dgvServicios.TabIndex = 0;
            dgvServicios.CellClick += dgvServicios_CellClick;
            //
            // lblModo
            //
            lblModo.AutoSize = true;
            lblModo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblModo.Location = new Point(30, 307);
            lblModo.Name = "lblModo";
            lblModo.Text = "Nuevo servicio";
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 340);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            txtNombre.Location = new Point(30, 362);
            txtNombre.MaxLength = 80;
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ej.: Clases de programación";
            txtNombre.Size = new Size(400, 23);
            txtNombre.TabIndex = 1;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(460, 340);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Text = "Categoría";
            //
            // cboCategoria
            //
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Location = new Point(460, 362);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(200, 23);
            cboCategoria.TabIndex = 2;
            //
            // lblHoras
            //
            lblHoras.AutoSize = true;
            lblHoras.Location = new Point(690, 340);
            lblHoras.Name = "lblHoras";
            lblHoras.Text = "Duración (horas)";
            //
            // nudHoras
            //
            nudHoras.Location = new Point(690, 362);
            nudHoras.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            nudHoras.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudHoras.Name = "nudHoras";
            nudHoras.Size = new Size(180, 23);
            nudHoras.TabIndex = 3;
            nudHoras.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblDescripcion
            //
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(30, 400);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Text = "Descripción";
            //
            // txtDescripcion
            //
            txtDescripcion.Location = new Point(30, 422);
            txtDescripcion.MaxLength = 250;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(400, 60);
            txtDescripcion.TabIndex = 4;
            //
            // lblModalidad
            //
            lblModalidad.AutoSize = true;
            lblModalidad.Location = new Point(460, 400);
            lblModalidad.Name = "lblModalidad";
            lblModalidad.Text = "Modalidad";
            //
            // cboModalidad
            //
            cboModalidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboModalidad.Location = new Point(460, 422);
            cboModalidad.Name = "cboModalidad";
            cboModalidad.Size = new Size(200, 23);
            cboModalidad.TabIndex = 5;
            //
            // lblDisponibilidad
            //
            lblDisponibilidad.AutoSize = true;
            lblDisponibilidad.Location = new Point(690, 400);
            lblDisponibilidad.Name = "lblDisponibilidad";
            lblDisponibilidad.Text = "Disponibilidad";
            //
            // cboDisponibilidad
            //
            cboDisponibilidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDisponibilidad.Location = new Point(690, 422);
            cboDisponibilidad.Name = "cboDisponibilidad";
            cboDisponibilidad.Size = new Size(180, 23);
            cboDisponibilidad.TabIndex = 6;
            //
            // btnNuevo
            //
            btnNuevo.Location = new Point(30, 505);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(170, 40);
            btnNuevo.TabIndex = 7;
            btnNuevo.Tag = "secundario";
            btnNuevo.Text = "+ Nuevo servicio";
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnGuardar
            //
            btnGuardar.Location = new Point(215, 505);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 40);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnActivar
            //
            btnActivar.Location = new Point(515, 505);
            btnActivar.Name = "btnActivar";
            btnActivar.Size = new Size(185, 40);
            btnActivar.TabIndex = 9;
            btnActivar.Tag = "secundario";
            btnActivar.Text = "Activar / desactivar";
            btnActivar.Click += btnActivar_Click;
            //
            // btnEliminar
            //
            btnEliminar.Location = new Point(715, 505);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(155, 40);
            btnEliminar.TabIndex = 10;
            btnEliminar.Tag = "secundario";
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            //
            // FrmServicios
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 570);
            Controls.Add(dgvServicios);
            Controls.Add(lblModo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblCategoria);
            Controls.Add(cboCategoria);
            Controls.Add(lblHoras);
            Controls.Add(nudHoras);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblModalidad);
            Controls.Add(cboModalidad);
            Controls.Add(lblDisponibilidad);
            Controls.Add(cboDisponibilidad);
            Controls.Add(btnNuevo);
            Controls.Add(btnGuardar);
            Controls.Add(btnActivar);
            Controls.Add(btnEliminar);
            Name = "FrmServicios";
            Text = "Mis servicios";
            Load += FrmServicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHoras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvServicios;
        private Label lblModo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private Label lblHoras;
        private NumericUpDown nudHoras;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblModalidad;
        private ComboBox cboModalidad;
        private Label lblDisponibilidad;
        private ComboBox cboDisponibilidad;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActivar;
        private Button btnEliminar;
    }
}
