using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class ReporteDAO : DAOBase
    {
        public ResumenDTO ObtenerResumen()
        {
            return Consultar(
                "SELECT (SELECT COUNT(*) FROM Usuarios WHERE Rol = 'Usuario') AS Usuarios, " +
                "(SELECT COUNT(*) FROM Servicios WHERE Activo = 1) AS ServiciosActivos, " +
                "(SELECT COUNT(*) FROM Solicitudes WHERE Estado = 'Completada') AS Intercambios, " +
                "(SELECT ISNULL(SUM(Horas), 0) FROM Solicitudes WHERE Estado = 'Completada') AS Horas",
                l => new ResumenDTO
                {
                    Usuarios = (int)l["Usuarios"],
                    ServiciosActivos = (int)l["ServiciosActivos"],
                    Intercambios = (int)l["Intercambios"],
                    HorasCompartidas = (int)l["Horas"]
                })[0];
        }

        // Intercambios completados en un rango de fechas [desde, hasta)
        public List<IntercambioDTO> ListarIntercambios(DateTime desde, DateTime hasta)
        {
            return Consultar(
                "SELECT so.FechaCompletada, se.Nombre AS Servicio, c.Nombre AS Categoria, pr.Nombre AS Proveedor, " +
                "su.Nombre AS Solicitante, so.Horas, v.Puntaje " +
                "FROM Solicitudes so " +
                "JOIN Servicios se ON se.Id = so.ServicioId " +
                "JOIN Categorias c ON c.Id = se.CategoriaId " +
                "JOIN Usuarios pr ON pr.Id = se.UsuarioId " +
                "JOIN Usuarios su ON su.Id = so.SolicitanteId " +
                "LEFT JOIN Valoraciones v ON v.SolicitudId = so.Id " +
                "WHERE so.Estado = 'Completada' AND so.FechaCompletada >= @desde AND so.FechaCompletada < @hasta " +
                "ORDER BY so.FechaCompletada DESC",
                l => new IntercambioDTO
                {
                    Fecha = (DateTime)l["FechaCompletada"],
                    Servicio = (string)l["Servicio"],
                    Categoria = (string)l["Categoria"],
                    Proveedor = (string)l["Proveedor"],
                    Solicitante = (string)l["Solicitante"],
                    Horas = (int)l["Horas"],
                    Puntaje = l["Puntaje"] == DBNull.Value ? null : Convert.ToInt32(l["Puntaje"])
                },
                P("@desde", desde), P("@hasta", hasta));
        }
    }
}
