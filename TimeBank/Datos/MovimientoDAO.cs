using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class MovimientoDAO : DAOBase
    {
        public List<MovimientoDTO> ListarPorUsuario(int usuarioId)
        {
            return Consultar("SELECT Id, SolicitudId, Horas, Concepto, Fecha FROM Movimientos " +
                             "WHERE UsuarioId = @usuario ORDER BY Fecha DESC, Id DESC",
                l => new MovimientoDTO
                {
                    Id = (int)l["Id"],
                    SolicitudId = l["SolicitudId"] as int?,
                    Horas = (int)l["Horas"],
                    Concepto = (string)l["Concepto"],
                    Fecha = (DateTime)l["Fecha"]
                },
                P("@usuario", usuarioId));
        }
    }
}
