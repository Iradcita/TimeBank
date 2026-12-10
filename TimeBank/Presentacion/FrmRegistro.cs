using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmRegistro : FormBase
    {
        private readonly UsuarioNegocio negocio = new UsuarioNegocio();

        public FrmRegistro()
        {
            InitializeComponent();
            cboDisponibilidad.Items.AddRange(ServicioNegocio.Horarios);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            UsuarioDTO nuevo = new UsuarioDTO
            {
                Nombre = txtNombre.Text,
                Correo = txtCorreo.Text,
                Telefono = txtTelefono.Text,
                Habilidades = txtHabilidades.Text,
                Intereses = txtIntereses.Text,
                Disponibilidad = cboDisponibilidad.Text
            };

            if (Ejecutar(() => negocio.Registrar(nuevo, txtClave.Text, txtConfirmar.Text),
                    "Cuenta creada. Recibiste 3 horas de bienvenida. Ya puedes iniciar sesión."))
                Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
