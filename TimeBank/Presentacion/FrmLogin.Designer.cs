namespace TimeBank.Presentacion
{
    partial class FrmLogin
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
            lblTitulo = new Label();
            lblLema = new Label();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            chkMostrar = new CheckBox();
            btnIngresar = new Button();
            lnkRegistro = new LinkLabel();
            btnSalir = new Button();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(25, 140, 130);
            lblTitulo.Location = new Point(0, 75);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(460, 50);
            lblTitulo.Text = "TimeBank";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblLema
            //
            lblLema.Font = new Font("Segoe UI", 11F);
            lblLema.Location = new Point(0, 125);
            lblLema.Name = "lblLema";
            lblLema.Size = new Size(460, 25);
            lblLema.Text = "Tu tiempo tiene valor";
            lblLema.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblCorreo
            //
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(60, 170);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Text = "Correo electrónico";
            //
            // txtCorreo
            //
            txtCorreo.Location = new Point(60, 192);
            txtCorreo.MaxLength = 100;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "usuario@correo.com";
            txtCorreo.Size = new Size(340, 23);
            txtCorreo.TabIndex = 0;
            //
            // lblClave
            //
            lblClave.AutoSize = true;
            lblClave.Location = new Point(60, 230);
            lblClave.Name = "lblClave";
            lblClave.Text = "Contraseña";
            //
            // txtClave
            //
            txtClave.Location = new Point(60, 252);
            txtClave.MaxLength = 64;
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(340, 23);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            //
            // chkMostrar
            //
            chkMostrar.AutoSize = true;
            chkMostrar.Location = new Point(60, 284);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.TabIndex = 2;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            //
            // btnIngresar
            //
            btnIngresar.Location = new Point(60, 318);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(340, 40);
            btnIngresar.TabIndex = 3;
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.Click += btnIngresar_Click;
            //
            // lnkRegistro
            //
            lnkRegistro.AutoSize = true;
            lnkRegistro.LinkColor = Color.FromArgb(25, 140, 130);
            lnkRegistro.Location = new Point(60, 377);
            lnkRegistro.Name = "lnkRegistro";
            lnkRegistro.TabIndex = 4;
            lnkRegistro.TabStop = true;
            lnkRegistro.Text = "¿No tienes cuenta? Crear cuenta";
            lnkRegistro.LinkClicked += lnkRegistro_LinkClicked;
            //
            // btnSalir
            //
            btnSalir.Location = new Point(300, 370);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(100, 32);
            btnSalir.TabIndex = 5;
            btnSalir.Tag = "secundario";
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            //
            // FrmLogin
            //
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 430);
            Controls.Add(lblTitulo);
            Controls.Add(lblLema);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(chkMostrar);
            Controls.Add(btnIngresar);
            Controls.Add(lnkRegistro);
            Controls.Add(btnSalir);
            Name = "FrmLogin";
            Text = "Inicio de sesión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblLema;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblClave;
        private TextBox txtClave;
        private CheckBox chkMostrar;
        private Button btnIngresar;
        private LinkLabel lnkRegistro;
        private Button btnSalir;
    }
}
