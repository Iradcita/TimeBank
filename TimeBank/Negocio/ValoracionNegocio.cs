using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    public class ValoracionNegocio
    {
        private readonly ValoracionDAO dao = new ValoracionDAO();
        private readonly SolicitudDAO solicitudDao = new SolicitudDAO();

        public List<SolicitudDTO> PendientesPorValorar() => solicitudDao.ListarSinValorar(Sesion.Actual.Id);

        public List<ValoracionDTO> Recibidas() => dao.ListarRecibidas(Sesion.Actual.Id);

        // Una valoracion por intercambio completado, hecha por quien recibio el servicio
        public void Registrar(int solicitudId, int puntaje, string comentario)
        {
            SolicitudDTO s = PendientesPorValorar().FirstOrDefault(x => x.Id == solicitudId)
                ?? throw new ReglaNegocioException("Solo puede valorar intercambios completados que recibió y aún no calificó.");

            dao.Insertar(new ValoracionDTO
            {
                SolicitudId = solicitudId,
                Puntaje = puntaje, // la propiedad valida el rango 1 a 5
                Comentario = Validador.Texto(comentario, "comentario", 200, false)
            });
            Auditoria.Registrar("Valorar servicio", s.Servicio + " | " + puntaje + " estrellas");
        }

        // Promedio con LINQ (0 si todavia no hay valoraciones)
        public static double Promedio(List<ValoracionDTO> valoraciones)
        {
            return valoraciones.Count == 0 ? 0 : Math.Round(valoraciones.Average(v => v.Puntaje), 1);
        }
    }
}
