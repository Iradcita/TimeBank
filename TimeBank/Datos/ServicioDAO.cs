using Microsoft.Data.SqlClient;
using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class ServicioDAO : DAOBase
    {
        // Servicio con su proveedor, categoria y reputacion (vista vw_Reputacion)
        private const string Seleccion =
            "SELECT s.Id, s.UsuarioId, u.Nombre AS Proveedor, s.CategoriaId, c.Nombre AS Categoria, " +
            "s.Nombre, s.Descripcion, s.Horas, s.Modalidad, s.Disponibilidad, s.Activo, " +
            "ISNULL(r.Promedio, 0) AS Reputacion, ISNULL(r.Cantidad, 0) AS Valoraciones " +
            "FROM Servicios s " +
            "JOIN Usuarios u ON u.Id = s.UsuarioId " +
            "JOIN Categorias c ON c.Id = s.CategoriaId " +
            "LEFT JOIN vw_Reputacion r ON r.UsuarioId = s.UsuarioId ";

        private static ServicioDTO Convertir(SqlDataReader l)
        {
            return new ServicioDTO
            {
                Id = (int)l["Id"],
                UsuarioId = (int)l["UsuarioId"],
                Proveedor = (string)l["Proveedor"],
                CategoriaId = (int)l["CategoriaId"],
                Categoria = (string)l["Categoria"],
                Nombre = (string)l["Nombre"],
                Descripcion = Texto(l, "Descripcion"),
                Horas = (int)l["Horas"],
                Modalidad = (string)l["Modalidad"],
                Disponibilidad = (string)l["Disponibilidad"],
                Activo = (bool)l["Activo"],
                Reputacion = Convert.ToDouble(l["Reputacion"]),
                Valoraciones = (int)l["Valoraciones"]
            };
        }

        public List<ServicioDTO> ListarPorUsuario(int usuarioId)
        {
            return Consultar(Seleccion + "WHERE s.UsuarioId = @usuario ORDER BY s.Nombre",
                Convertir, P("@usuario", usuarioId));
        }

        // Servicios activos de otros usuarios no bloqueados (para el explorador)
        public List<ServicioDTO> ListarDisponibles(int usuarioId)
        {
            return Consultar(Seleccion + "WHERE s.Activo = 1 AND u.Bloqueado = 0 AND s.UsuarioId <> @usuario",
                Convertir, P("@usuario", usuarioId));
        }

        public void Insertar(ServicioDTO s)
        {
            Ejecutar("INSERT INTO Servicios (UsuarioId, CategoriaId, Nombre, Descripcion, Horas, Modalidad, Disponibilidad) " +
                     "VALUES (@usuario, @categoria, @nombre, @descripcion, @horas, @modalidad, @disponibilidad)",
                P("@usuario", s.UsuarioId), P("@categoria", s.CategoriaId), P("@nombre", s.Nombre),
                P("@descripcion", s.Descripcion), P("@horas", s.Horas), P("@modalidad", s.Modalidad),
                P("@disponibilidad", s.Disponibilidad));
        }

        // El WHERE incluye al dueno: nadie puede modificar servicios ajenos
        public bool Actualizar(ServicioDTO s)
        {
            return Ejecutar("UPDATE Servicios SET CategoriaId = @categoria, Nombre = @nombre, Descripcion = @descripcion, " +
                            "Horas = @horas, Modalidad = @modalidad, Disponibilidad = @disponibilidad " +
                            "WHERE Id = @id AND UsuarioId = @usuario",
                P("@categoria", s.CategoriaId), P("@nombre", s.Nombre), P("@descripcion", s.Descripcion),
                P("@horas", s.Horas), P("@modalidad", s.Modalidad), P("@disponibilidad", s.Disponibilidad),
                P("@id", s.Id), P("@usuario", s.UsuarioId)) == 1;
        }

        public bool CambiarEstado(int id, int usuarioId, bool activo)
        {
            return Ejecutar("UPDATE Servicios SET Activo = @activo WHERE Id = @id AND UsuarioId = @usuario",
                P("@activo", activo), P("@id", id), P("@usuario", usuarioId)) == 1;
        }

        public bool TieneSolicitudes(int id)
        {
            return (int)Escalar("SELECT COUNT(*) FROM Solicitudes WHERE ServicioId = @id", P("@id", id)) > 0;
        }

        public bool Eliminar(int id, int usuarioId)
        {
            return Ejecutar("DELETE FROM Servicios WHERE Id = @id AND UsuarioId = @usuario",
                P("@id", id), P("@usuario", usuarioId)) == 1;
        }
    }
}
