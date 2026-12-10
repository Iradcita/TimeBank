using Microsoft.Data.SqlClient;
using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class SolicitudDAO : DAOBase
    {
        private const string Seleccion =
            "SELECT so.Id, so.ServicioId, se.Nombre AS Servicio, se.UsuarioId AS ProveedorId, pr.Nombre AS Proveedor, " +
            "so.SolicitanteId, su.Nombre AS Solicitante, so.Horas, so.FechaPropuesta, so.Estado, " +
            "so.ConfirmaSolicitante, so.ConfirmaProveedor " +
            "FROM Solicitudes so " +
            "JOIN Servicios se ON se.Id = so.ServicioId " +
            "JOIN Usuarios pr ON pr.Id = se.UsuarioId " +
            "JOIN Usuarios su ON su.Id = so.SolicitanteId ";

        private static SolicitudDTO Convertir(SqlDataReader l)
        {
            return new SolicitudDTO
            {
                Id = (int)l["Id"],
                ServicioId = (int)l["ServicioId"],
                Servicio = (string)l["Servicio"],
                ProveedorId = (int)l["ProveedorId"],
                Proveedor = (string)l["Proveedor"],
                SolicitanteId = (int)l["SolicitanteId"],
                Solicitante = (string)l["Solicitante"],
                Horas = (int)l["Horas"],
                FechaPropuesta = (DateTime)l["FechaPropuesta"],
                Estado = (string)l["Estado"],
                ConfirmaSolicitante = (bool)l["ConfirmaSolicitante"],
                ConfirmaProveedor = (bool)l["ConfirmaProveedor"]
            };
        }

        public SolicitudDTO ObtenerPorId(int id)
        {
            return Consultar(Seleccion + "WHERE so.Id = @id", Convertir, P("@id", id)).FirstOrDefault();
        }

        public List<SolicitudDTO> ListarRecibidas(int usuarioId)
        {
            return Consultar(Seleccion + "WHERE se.UsuarioId = @usuario ORDER BY so.FechaCreacion DESC",
                Convertir, P("@usuario", usuarioId));
        }

        public List<SolicitudDTO> ListarEnviadas(int usuarioId)
        {
            return Consultar(Seleccion + "WHERE so.SolicitanteId = @usuario ORDER BY so.FechaCreacion DESC",
                Convertir, P("@usuario", usuarioId));
        }

        public List<SolicitudDTO> ListarTodas()
        {
            return Consultar(Seleccion + "ORDER BY so.FechaCreacion DESC", Convertir);
        }

        // Intercambios completados que el usuario recibio y todavia no califico
        public List<SolicitudDTO> ListarSinValorar(int usuarioId)
        {
            return Consultar(Seleccion +
                "WHERE so.SolicitanteId = @usuario AND so.Estado = 'Completada' " +
                "AND NOT EXISTS (SELECT 1 FROM Valoraciones v WHERE v.SolicitudId = so.Id)",
                Convertir, P("@usuario", usuarioId));
        }

        public bool ExisteEnCurso(int servicioId, int solicitanteId)
        {
            return (int)Escalar("SELECT COUNT(*) FROM Solicitudes WHERE ServicioId = @servicio AND SolicitanteId = @solicitante " +
                                "AND Estado IN ('Pendiente', 'Aceptada', 'Por confirmar')",
                P("@servicio", servicioId), P("@solicitante", solicitanteId)) > 0;
        }

        public void Insertar(SolicitudDTO s)
        {
            Ejecutar("INSERT INTO Solicitudes (ServicioId, SolicitanteId, Horas, FechaPropuesta) " +
                     "VALUES (@servicio, @solicitante, @horas, @fecha)",
                P("@servicio", s.ServicioId), P("@solicitante", s.SolicitanteId),
                P("@horas", s.Horas), P("@fecha", s.FechaPropuesta.Date));
        }

        // Solo cambia el estado si sigue siendo el esperado (evita procesar dos veces)
        public bool CambiarEstado(int id, string estadoNuevo, string estadoActual)
        {
            return Ejecutar("UPDATE Solicitudes SET Estado = @nuevo WHERE Id = @id AND Estado = @actual",
                P("@nuevo", estadoNuevo), P("@id", id), P("@actual", estadoActual)) == 1;
        }

        // Aceptar: cambia el estado y reserva las horas del solicitante
        public bool Aceptar(SolicitudDTO s)
        {
            return EnTransaccion(t =>
            {
                if (Ejecutar(t, "UPDATE Solicitudes SET Estado = 'Aceptada' WHERE Id = @id AND Estado = 'Pendiente'",
                        P("@id", s.Id)) != 1)
                    return false;

                // La condicion del WHERE impide reservar mas horas de las disponibles
                return Ejecutar(t, "UPDATE Usuarios SET Reservado = Reservado + @horas " +
                                   "WHERE Id = @solicitante AND Saldo - Reservado >= @horas",
                    P("@horas", s.Horas), P("@solicitante", s.SolicitanteId)) == 1;
            });
        }

        // Marca la confirmacion de una de las partes. Si ya confirmaron ambas,
        // transfiere las horas y registra los movimientos en la misma transaccion.
        public bool Confirmar(SolicitudDTO s, bool esProveedor)
        {
            return EnTransaccion(t =>
            {
                if (Ejecutar(t, "UPDATE Solicitudes SET " +
                                "ConfirmaProveedor = CASE WHEN @esProveedor = 1 THEN 1 ELSE ConfirmaProveedor END, " +
                                "ConfirmaSolicitante = CASE WHEN @esProveedor = 0 THEN 1 ELSE ConfirmaSolicitante END, " +
                                "Estado = 'Por confirmar' " +
                                "WHERE Id = @id AND Estado IN ('Aceptada', 'Por confirmar')",
                        P("@esProveedor", esProveedor), P("@id", s.Id)) != 1)
                    return false;

                int completada = Ejecutar(t, "UPDATE Solicitudes SET Estado = 'Completada', FechaCompletada = GETDATE() " +
                                             "WHERE Id = @id AND ConfirmaProveedor = 1 AND ConfirmaSolicitante = 1",
                    P("@id", s.Id));

                if (completada == 1)
                {
                    Ejecutar(t,
                        "UPDATE Usuarios SET Saldo = Saldo - @horas, Reservado = Reservado - @horas WHERE Id = @solicitante; " +
                        "UPDATE Usuarios SET Saldo = Saldo + @horas WHERE Id = @proveedor; " +
                        "INSERT INTO Movimientos (UsuarioId, SolicitudId, Horas, Concepto) VALUES " +
                        "(@solicitante, @id, -@horas, @recibido), (@proveedor, @id, @horas, @brindado);",
                        P("@horas", s.Horas), P("@solicitante", s.SolicitanteId), P("@proveedor", s.ProveedorId),
                        P("@id", s.Id), P("@recibido", "Servicio recibido: " + s.Servicio),
                        P("@brindado", "Servicio brindado: " + s.Servicio));
                }
                return true;
            });
        }

        // Cancela y, si las horas ya estaban reservadas, las libera
        public bool Cancelar(SolicitudDTO s)
        {
            return EnTransaccion(t =>
            {
                if (Ejecutar(t, "UPDATE Solicitudes SET Estado = 'Cancelada' WHERE Id = @id AND Estado = @actual",
                        P("@id", s.Id), P("@actual", s.Estado)) != 1)
                    return false;

                if (s.Estado != "Pendiente")
                    Ejecutar(t, "UPDATE Usuarios SET Reservado = Reservado - @horas WHERE Id = @solicitante",
                        P("@horas", s.Horas), P("@solicitante", s.SolicitanteId));
                return true;
            });
        }
    }
}
