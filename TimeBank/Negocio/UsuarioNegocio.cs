using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    public class UsuarioNegocio
    {
        private const int BonoBienvenida = 3;
        private const int MaximoIntentos = 5;
        private const string MensajeAccesoInvalido = "Correo o contraseña incorrectos.";

        private readonly UsuarioDAO dao = new UsuarioDAO();

        // Autenticacion: verifica el hash, cuenta intentos fallidos y abre la sesion
        public UsuarioDTO IniciarSesion(string correo, string clave)
        {
            correo = (correo ?? "").Trim().ToLowerInvariant();
            if (correo == "" || string.IsNullOrEmpty(clave))
                throw new ReglaNegocioException("Ingrese el correo y la contraseña.");

            var (usuario, hash) = dao.BuscarCredenciales(correo);

            if (usuario == null)
            {
                Auditoria.Registrar("Inicio de sesión", "Correo no registrado", false, correo);
                throw new ReglaNegocioException(MensajeAccesoInvalido);
            }

            if (usuario.Bloqueado)
            {
                Auditoria.Registrar("Inicio de sesión", "Intento en cuenta bloqueada", false, correo);
                throw new ReglaNegocioException("La cuenta está bloqueada. Contacte al administrador.");
            }

            if (!Seguridad.VerificarClave(clave, hash))
            {
                bool bloqueada = dao.RegistrarIntentoFallido(usuario.Id, MaximoIntentos);
                Auditoria.Registrar("Inicio de sesión",
                    bloqueada ? "Cuenta bloqueada por intentos fallidos" : "Contraseña incorrecta", false, correo);
                throw new ReglaNegocioException(bloqueada
                    ? "Demasiados intentos fallidos. La cuenta fue bloqueada."
                    : MensajeAccesoInvalido);
            }

            dao.ReiniciarIntentos(usuario.Id);
            Sesion.Iniciar(usuario);
            Auditoria.Registrar("Inicio de sesión", "Rol: " + usuario.Rol);
            return usuario;
        }

        public void CerrarSesion()
        {
            if (Sesion.Usuario != null)
                Auditoria.Registrar("Cierre de sesión", "");
            Sesion.Cerrar();
        }

        public void Registrar(UsuarioDTO u, string clave, string confirmacion)
        {
            u.Nombre = Validador.Nombre(u.Nombre);
            u.Correo = Validador.Correo(u.Correo);
            u.Telefono = Validador.Telefono(u.Telefono);
            u.Habilidades = Validador.Texto(u.Habilidades, "habilidades", 150);
            u.Intereses = Validador.Texto(u.Intereses, "intereses", 150);
            u.Disponibilidad = Validador.Texto(u.Disponibilidad, "disponibilidad", 30);
            Validador.Clave(clave, confirmacion);

            if (dao.ExisteCorreo(u.Correo))
                throw new ReglaNegocioException("Ya existe una cuenta con ese correo.");

            u.Rol = "Usuario"; // el registro publico nunca crea administradores
            dao.Registrar(u, Seguridad.GenerarHash(clave), BonoBienvenida);
            Auditoria.Registrar("Registro de usuario", "Bonificación inicial de " + BonoBienvenida + " h", true, u.Correo);
        }

        // Vuelve a leer al usuario conectado (por ejemplo, para ver su saldo actualizado)
        public UsuarioDTO Refrescar()
        {
            UsuarioDTO u = dao.ObtenerPorId(Sesion.Actual.Id)
                ?? throw new ReglaNegocioException("El usuario ya no existe.");
            Sesion.Iniciar(u);
            return u;
        }

        public List<UsuarioDTO> Listar()
        {
            Sesion.ExigirAdmin();
            return dao.Listar();
        }

        public void CambiarBloqueo(int id)
        {
            Sesion.ExigirAdmin();
            if (id == Sesion.Actual.Id)
                throw new ReglaNegocioException("No puede bloquear su propia cuenta.");

            UsuarioDTO u = dao.ObtenerPorId(id) ?? throw new ReglaNegocioException("El usuario no existe.");
            dao.CambiarBloqueo(id, !u.Bloqueado);
            Auditoria.Registrar(u.Bloqueado ? "Desbloquear usuario" : "Bloquear usuario", u.Correo);
        }
    }
}
