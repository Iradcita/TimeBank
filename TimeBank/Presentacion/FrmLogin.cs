using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmLogin : FormBase
    {
        private readonly UsuarioNegocio negocio = new UsuarioNegocio();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            UsuarioDTO usuario = null;
            if (!Ejecutar(() => usuario = negocio.IniciarSesion(txtCorreo.Text, txtClave.Text)))
                return;

            // Autorizacion: cada rol abre un menu diferente
            Form menu = usuario.Rol == "Administrador" ? new FrmAdministrador() : new FrmDashboard();
            txtClave.Clear();
            Hide();
            menu.ShowDialog();
            menu.Dispose();
            negocio.CerrarSesion();
            Show();
            txtCorreo.Focus();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void lnkRegistro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using FrmRegistro registro = new FrmRegistro();
            registro.ShowDialog(this);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
