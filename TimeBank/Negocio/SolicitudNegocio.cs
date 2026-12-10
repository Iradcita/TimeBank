using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    // Flujo de un intercambio: Pendiente > Aceptada > Por confirmar > Completada
    public class SolicitudNegocio
    {
        private const string MensajeDesactualizado = "La solicitud cambió de estado. Actualice la lista e intente de nuevo.";

        private readonly SolicitudDAO dao = new SolicitudDAO();

        public List<SolicitudDTO> ListarRecibidas() => dao.ListarRecibidas(Sesion.Actual.Id);

        public List<SolicitudDTO> ListarEnviadas() => dao.ListarEnviadas(Sesion.Actual.Id);

        public List<SolicitudDTO> ListarTodas()
        {
            Sesion.ExigirAdmin();
            return dao.ListarTodas();
        }

        public void Solicitar(ServicioDTO servicio, DateTime fecha)
        {
            UsuarioDTO yo = new UsuarioNegocio().Refrescar();

            if (servicio.UsuarioId == yo.Id)
                throw new ReglaNegocioException("No puede solicitar su propio servicio.");
            if (fecha.Date < DateTime.Today)
                throw new ReglaNegocioException("La fecha propuesta no puede ser anterior a hoy.");
            if (yo.Disponible < servicio.Horas)
                throw new ReglaNegocioException($"Saldo insuficiente: el servicio requiere {servicio.Horas} h y usted tiene {yo.Disponible} h disponibles.");
            if (dao.ExisteEnCurso(servicio.Id, yo.Id))
                throw new ReglaNegocioException("Ya tiene una solicitud en curso para este servicio.");

            dao.Insertar(new SolicitudDTO
            {
                ServicioId = servicio.Id,
                SolicitanteId = yo.Id,
                Horas = servicio.Horas,
                FechaPropuesta = fecha
            });
            Auditoria.Registrar("Solicitar servicio", servicio.Nombre);
        }

        public void Aceptar(int id)
        {
            SolicitudDTO s = ObtenerComoProveedor(id);
            if (s.Estado != "Pendiente")
                throw new ReglaNegocioException("Solo se pueden aceptar solicitudes pendientes.");
            if (!dao.Aceptar(s))
                throw new ReglaNegocioException("No se pudo aceptar: el solicitante ya no tiene saldo suficiente o la solicitud cambió.");
            Auditoria.Registrar("Aceptar solicitud", s.Servicio + " | reserva de " + s.Horas + " h");
        }

        public void Rechazar(int id)
        {
            SolicitudDTO s = ObtenerComoProveedor(id);
            if (s.Estado != "Pendiente")
                throw new ReglaNegocioException("Solo se pueden rechazar solicitudes pendientes.");
            if (!dao.CambiarEstado(id, "Rechazada", "Pendiente"))
                throw new ReglaNegocioException(MensajeDesactualizado);
            Auditoria.Registrar("Rechazar solicitud", s.Servicio);
        }

        // Devuelve true si con esta confirmacion el intercambio quedo completado
        public bool Confirmar(int id)
        {
            SolicitudDTO s = Obtener(id);
            int yo = Sesion.Actual.Id;
            bool esProveedor = s.ProveedorId == yo;

            if (!esProveedor && s.SolicitanteId != yo)
                throw new ReglaNegocioException("Solo las partes del intercambio pueden confirmarlo.");
            if (s.Estado != "Aceptada" && s.Estado != "Por confirmar")
                throw new ReglaNegocioException("Solo se pueden confirmar intercambios aceptados.");
            if ((esProveedor && s.ConfirmaProveedor) || (!esProveedor && s.ConfirmaSolicitante))
                throw new ReglaNegocioException("Usted ya confirmó este intercambio. Falta la confirmación de la otra parte.");

            if (!dao.Confirmar(s, esProveedor))
                throw new ReglaNegocioException(MensajeDesactualizado);

            bool completada = Obtener(id).Estado == "Completada";
            Auditoria.Registrar(completada ? "Intercambio completado" : "Confirmar intercambio",
                s.Servicio + (completada ? " | " + s.Horas + " h transferidas" : ""));
            return completada;
        }

        // Pueden cancelar las partes o el administrador (para resolver conflictos)
        public void Cancelar(int id)
        {
            SolicitudDTO s = Obtener(id);
            int yo = Sesion.Actual.Id;
            if (!Sesion.EsAdmin && s.ProveedorId != yo && s.SolicitanteId != yo)
                throw new ReglaNegocioException("No tiene permiso para cancelar esta solicitud.");
            if (s.Estado == "Completada" || s.Estado == "Rechazada" || s.Estado == "Cancelada")
                throw new ReglaNegocioException("La solicitud ya está " + s.Estado.ToLower() + " y no se puede cancelar.");

            if (!dao.Cancelar(s))
                throw new ReglaNegocioException(MensajeDesactualizado);
            Auditoria.Registrar("Cancelar solicitud", s.Servicio + (s.Estado != "Pendiente" ? " | reserva liberada" : ""));
        }

        private SolicitudDTO Obtener(int id)
        {
            return dao.ObtenerPorId(id) ?? throw new ReglaNegocioException("La solicitud no existe.");
        }

        private SolicitudDTO ObtenerComoProveedor(int id)
        {
            SolicitudDTO s = Obtener(id);
            if (s.ProveedorId != Sesion.Actual.Id)
                throw new ReglaNegocioException("Solo el proveedor del servicio puede responder esta solicitud.");
            return s;
        }
    }
}
