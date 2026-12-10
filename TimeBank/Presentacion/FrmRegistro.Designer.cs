namespace TimeBank.Presentacion
{
    partial class FrmRegistro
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            lblConfirmar = new Label();
            txtConfirmar = new TextBox();
            lblHabilidades = new Label();
            txtHabilidades = new TextBox();
            lblIntereses = new Label();
            txtIntereses = new TextBox();
            lblDisponibilidad = new Label();
            cboDisponibilidad = new ComboBox();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            lblBono = new Label();
            SuspendLayout();
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(40, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre completo";
            //
            // txtNombre
            //
            txtNombre.Location = new Point(40, 97);
            txtNombre.MaxLength = 80;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(290, 23);
            txtNombre.TabIndex = 0;
            //
            // lblCorreo
            //
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(370, 75);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Text = "Correo";
            //
            // txtCorreo
            //
            txtCorreo.Location = new Point(370, 97);
            txtCorreo.MaxLength = 100;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "usuario@correo.com";
            txtCorreo.Size = new Size(290, 23);
            txtCorreo.TabIndex = 1;
            //
            // lblTelefono
            //
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(40, 140);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono (opcional)";
            //
            // txtTelefono
            //
            txtTelefono.Location = new Point(40, 162);
            txtTelefono.MaxLength = 8;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "8 dígitos";
            txtTelefono.Size = new Size(290, 23);
            txtTelefono.TabIndex = 2;
            //
            // lblClave
            //
            lblClave.AutoSize = true;
            lblClave.Location = new Point(370, 140);
            lblClave.Name = "lblClave";
            lblClave.Text = "Contraseña";
            //
            // txtClave
            //
            txtClave.Location = new Point(370, 162);
            txtClave.MaxLength = 64;
            txtClave.Name = "txtClave";
            txtClave.PlaceholderText = "Mínimo 8, con letras y números";
            txtClave.Size = new Size(290, 23);
            txtClave.TabIndex = 3;
            txtClave.UseSystemPasswordChar = true;
            //
            // lblConfirmar
            //
            lblConfirmar.AutoSize = true;
            lblConfirmar.Location = new Point(40, 205);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Text = "Confirmar contraseña";
            //
            // txtConfirmar
            //
            txtConfirmar.Location = new Point(40, 227);
            txtConfirmar.MaxLength = 64;
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(290, 23);
            txtConfirmar.TabIndex = 4;
            txtConfirmar.UseSystemPasswordChar = true;
            //
            // lblHabilidades
            //
            lblHabilidades.AutoSize = true;
            lblHabilidades.Location = new Point(370, 205);
            lblHabilidades.Name = "lblHabilidades";
            lblHabilidades.Text = "Habilidades (lo que puedes enseñar)";
            //
            // txtHabilidades
            //
            txtHabilidades.Location = new Point(370, 227);
            txtHabilidades.MaxLength = 150;
            txtHabilidades.Name = "txtHabilidades";
            txtHabilidades.PlaceholderText = "Ej.: Informática, Cocina";
            txtHabilidades.Size = new Size(290, 23);
            txtHabilidades.TabIndex = 5;
            //
            // lblIntereses
            //
            lblIntereses.AutoSize = true;
            lblIntereses.Location = new Point(40, 270);
            lblIntereses.Name = "lblIntereses";
            lblIntereses.Text = "Intereses (lo que quieres aprender)";
            //
            // txtIntereses
            //
            txtIntereses.Location = new Point(40, 292);
            txtIntereses.MaxLength = 150;
            txtIntereses.Name = "txtIntereses";
            txtIntereses.PlaceholderText = "Ej.: Inglés, Tecnología";
            txtIntereses.Size = new Size(290, 23);
            txtIntereses.TabIndex = 6;
            //
            // lblDisponibilidad
            //
            lblDisponibilidad.AutoSize = true;
            lblDisponibilidad.Location = new Point(370, 270);
            lblDisponibilidad.Name = "lblDisponibilidad";
            lblDisponibilidad.Text = "Disponibilidad";
            //
            // cboDisponibilidad
            //
            cboDisponibilidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDisponibilidad.Location = new Point(370, 292);
            cboDisponibilidad.Name = "cboDisponibilidad";
            cboDisponibilidad.Size = new Size(290, 23);
            cboDisponibilidad.TabIndex = 7;
            //
            // btnRegistrar
            //
            btnRegistrar.Location = new Point(40, 350);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(290, 40);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrarse";
            btnRegistrar.Click += btnRegistrar_Click;
            //
            // btnCancelar
            //
            btnCancelar.Location = new Point(40, 400);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(290, 32);
            btnCancelar.TabIndex = 9;
            btnCancelar.Tag = "secundario";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            //
            // lblBono
            //
            lblBono.AutoSize = true;
            lblBono.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBono.ForeColor = Color.FromArgb(25, 140, 130);
            lblBono.Location = new Point(370, 359);
            lblBono.Name = "lblBono";
            lblBono.Text = "Bonificación inicial: 3 h";
            //
            // FrmRegistro
            //
            AcceptButton = btnRegistrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 455);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(lblConfirmar);
            Controls.Add(txtConfirmar);
            Controls.Add(lblHabilidades);
            Controls.Add(txtHabilidades);
            Controls.Add(lblIntereses);
            Controls.Add(txtIntereses);
            Controls.Add(lblDisponibilidad);
            Controls.Add(cboDisponibilidad);
            Controls.Add(btnRegistrar);
            Controls.Add(btnCancelar);
            Controls.Add(lblBono);
            Name = "FrmRegistro";
            Text = "Registro de usuarios";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblClave;
        private TextBox txtClave;
        private Label lblConfirmar;
        private TextBox txtConfirmar;
        private Label lblHabilidades;
        private TextBox txtHabilidades;
        private Label lblIntereses;
        private TextBox txtIntereses;
        private Label lblDisponibilidad;
        private ComboBox cboDisponibilidad;
        private Button btnRegistrar;
        private Button btnCancelar;
        private Label lblBono;
    }
}
