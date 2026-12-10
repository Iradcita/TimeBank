using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class ValoracionDAO : DAOBase
    {
        public void Insertar(ValoracionDTO v)
        {
            Ejecutar("INSERT INTO Valoraciones (SolicitudId, Puntaje, Comentario) VALUES (@solicitud, @puntaje, @comentario)",
                P("@solicitud", v.SolicitudId), P("@puntaje", v.Puntaje), P("@comentario", v.Comentario));
        }

        // Valoraciones que otros dieron a los servicios del usuario
        public List<ValoracionDTO> ListarRecibidas(int usuarioId)
        {
            return Consultar(
                "SELECT v.Id, v.SolicitudId, se.Nombre AS Servicio, su.Nombre AS Evaluador, v.Puntaje, v.Comentario, v.Fecha " +
                "FROM Valoraciones v " +
                "JOIN Solicitudes so ON so.Id = v.SolicitudId " +
                "JOIN Servicios se ON se.Id = so.ServicioId " +
                "JOIN Usuarios su ON su.Id = so.SolicitanteId " +
                "WHERE se.UsuarioId = @usuario ORDER BY v.Fecha DESC",
                l => new ValoracionDTO
                {
                    Id = (int)l["Id"],
                    SolicitudId = (int)l["SolicitudId"],
                    Servicio = (string)l["Servicio"],
                    Evaluador = (string)l["Evaluador"],
                    Puntaje = Convert.ToInt32(l["Puntaje"]),
                    Comentario = Texto(l, "Comentario"),
                    Fecha = (DateTime)l["Fecha"]
                },
                P("@usuario", usuarioId));
        }
    }
}
