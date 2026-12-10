using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    // Registro de operaciones importantes en la tabla Bitacora
    public static class Auditoria
    {
        private static readonly BitacoraDAO dao = new BitacoraDAO();

        public static void Registrar(string accion, string detalle, bool exito = true, string usuario = null)
        {
            try
            {
                dao.Insertar(new BitacoraDTO
                {
                    Usuario = usuario ?? Sesion.Usuario?.Correo ?? "Sistema",
                    Accion = accion,
                    Detalle = detalle.Length > 250 ? detalle.Substring(0, 250) : detalle,
                    Resultado = exito ? "Éxito" : "Fallo"
                });
            }
            catch (Exception)
            {
                // Si la bitacora falla no se detiene la operacion principal
            }
        }

        // El detalle tecnico del error queda en la bitacora; al usuario se le muestra un mensaje general
        public static void RegistrarError(string pantalla, Exception ex)
        {
            Registrar("Error en " + pantalla, ex.GetType().Name + ": " + ex.Message, false);
        }

        public static List<BitacoraDTO> Listar()
        {
            Sesion.ExigirAdmin();
            return dao.Listar();
        }
    }
}
