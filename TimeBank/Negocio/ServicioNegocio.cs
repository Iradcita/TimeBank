using System.Globalization;
using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    public class ServicioNegocio
    {
        public static readonly string[] Modalidades = { "Presencial", "Virtual" };
        public static readonly string[] Horarios = { "Mañanas", "Tardes", "Noches", "Fines de semana", "Flexible" };

        private readonly ServicioDAO dao = new ServicioDAO();

        public List<ServicioDTO> ListarMios() => dao.ListarPorUsuario(Sesion.Actual.Id);

        public void Guardar(ServicioDTO s)
        {
            s.Nombre = Validador.Texto(s.Nombre, "nombre", 80);
            s.Descripcion = Validador.Texto(s.Descripcion, "descripción", 250, false);
            if (s.CategoriaId <= 0)
                throw new ReglaNegocioException("Seleccione una categoría.");
            if (!Modalidades.Contains(s.Modalidad))
                throw new ReglaNegocioException("Seleccione una modalidad.");
            if (!Horarios.Contains(s.Disponibilidad))
                throw new ReglaNegocioException("Seleccione la disponibilidad.");

            s.UsuarioId = Sesion.Actual.Id;
            if (s.Id == 0)
            {
                dao.Insertar(s);
                Auditoria.Registrar("Publicar servicio", s.Nombre);
            }
            else
            {
                if (!dao.Actualizar(s))
                    throw new ReglaNegocioException("No se encontró el servicio o no le pertenece.");
                Auditoria.Registrar("Editar servicio", s.Nombre);
            }
        }

        public void CambiarEstado(int id, bool activo)
        {
            if (!dao.CambiarEstado(id, Sesion.Actual.Id, activo))
                throw new ReglaNegocioException("No se encontró el servicio o no le pertenece.");
            Auditoria.Registrar(activo ? "Activar servicio" : "Desactivar servicio", "Id " + id);
        }

        // Si el servicio ya tiene solicitudes no se borra (se perderia el historial): se desactiva
        public string Eliminar(int id)
        {
            int usuarioId = Sesion.Actual.Id;
            if (dao.TieneSolicitudes(id))
            {
                CambiarEstado(id, false);
                return "El servicio tiene solicitudes registradas, por eso se desactivó en lugar de eliminarse.";
            }
            if (!dao.Eliminar(id, usuarioId))
                throw new ReglaNegocioException("No se encontró el servicio o no le pertenece.");
            Auditoria.Registrar("Eliminar servicio", "Id " + id);
            return "Servicio eliminado.";
        }

        // Recomendaciones: compatibilidad = intereses 40% + horario 25% + reputacion 20% + saldo 15%
        public List<ServicioDTO> Recomendar()
        {
            UsuarioDTO yo = new UsuarioNegocio().Refrescar();
            string[] intereses = yo.Intereses.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            List<ServicioDTO> servicios = dao.ListarDisponibles(yo.Id);
            foreach (ServicioDTO s in servicios)
            {
                double puntos = 0;
                string texto = s.Nombre + " " + s.Categoria + " " + s.Descripcion;

                if (intereses.Any(i => Contiene(texto, i)))
                    puntos += 40;
                if (s.Disponibilidad == yo.Disponibilidad || s.Disponibilidad == "Flexible" || yo.Disponibilidad == "Flexible")
                    puntos += 25;
                puntos += s.Valoraciones == 0 ? 10 : 20 * s.Reputacion / 5; // sin valoraciones cuenta la mitad
                if (yo.Disponible >= s.Horas)
                    puntos += 15;

                s.Compatibilidad = (int)Math.Round(puntos);
            }

            return servicios.OrderByDescending(s => s.Compatibilidad)
                            .ThenByDescending(s => s.Reputacion)
                            .ToList();
        }

        // Busqueda sin distinguir mayusculas ni tildes ("tecnologia" encuentra "Tecnología")
        public static bool Contiene(string texto, string buscado)
        {
            return CultureInfo.InvariantCulture.CompareInfo.IndexOf(texto, buscado,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
        }
    }
}
