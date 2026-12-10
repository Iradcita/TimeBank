using TimeBank.DTO;

namespace TimeBank.Negocio
{
    // Usuario conectado. Solo la capa de negocio puede cambiarlo (set privado).
    public static class Sesion
    {
        public static UsuarioDTO Usuario { get; private set; }

        public static bool EsAdmin => Usuario != null && Usuario.Rol == "Administrador";

        // Devuelve el usuario conectado o detiene la operacion si no hay sesion
        public static UsuarioDTO Actual
        {
            get
            {
                if (Usuario == null)
                    throw new ReglaNegocioException("Debe iniciar sesión.");
                return Usuario;
            }
        }

        public static void Iniciar(UsuarioDTO usuario) => Usuario = usuario;

        public static void Cerrar() => Usuario = null;

        // Autorizacion: las acciones de administracion se validan aqui, no solo en la pantalla
        public static void ExigirAdmin()
        {
            if (!EsAdmin)
                throw new ReglaNegocioException("Acceso denegado: esta acción es exclusiva del administrador.");
        }
    }
}
