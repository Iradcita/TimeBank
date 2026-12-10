using Microsoft.Data.SqlClient;
using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class UsuarioDAO : DAOBase
    {
        // Parte fija de las consultas (texto constante, sin datos del usuario)
        private const string Seleccion =
            "SELECT Id, Nombre, Correo, Telefono, Rol, Habilidades, Intereses, Disponibilidad, " +
            "Saldo, Reservado, Bloqueado, FechaRegistro, ClaveHash FROM Usuarios ";

        private static UsuarioDTO Convertir(SqlDataReader l)
        {
            return new UsuarioDTO
            {
                Id = (int)l["Id"],
                Nombre = (string)l["Nombre"],
                Correo = (string)l["Correo"],
                Telefono = Texto(l, "Telefono"),
                Rol = (string)l["Rol"],
                Habilidades = Texto(l, "Habilidades"),
                Intereses = Texto(l, "Intereses"),
                Disponibilidad = Texto(l, "Disponibilidad"),
                Saldo = (int)l["Saldo"],
                Reservado = (int)l["Reservado"],
                Bloqueado = (bool)l["Bloqueado"],
                FechaRegistro = (DateTime)l["FechaRegistro"]
            };
        }

        // Devuelve el usuario y el hash guardado para verificar la contrasena
        public (UsuarioDTO usuario, string hash) BuscarCredenciales(string correo)
        {
            var filas = Consultar(Seleccion + "WHERE Correo = @correo",
                l => (Convertir(l), (string)l["ClaveHash"]), P("@correo", correo));
            return filas.Count == 0 ? (null, "") : filas[0];
        }

        public UsuarioDTO ObtenerPorId(int id)
        {
            return Consultar(Seleccion + "WHERE Id = @id", Convertir, P("@id", id)).FirstOrDefault();
        }

        public List<UsuarioDTO> Listar()
        {
            return Consultar(Seleccion + "ORDER BY Rol, Nombre", Convertir);
        }

        public bool ExisteCorreo(string correo)
        {
            return (int)Escalar("SELECT COUNT(*) FROM Usuarios WHERE Correo = @correo", P("@correo", correo)) > 0;
        }

        // Crea la cuenta y registra la bonificacion de bienvenida en una sola transaccion
        public void Registrar(UsuarioDTO u, string hash, int bono)
        {
            EnTransaccion(t =>
            {
                Ejecutar(t,
                    "INSERT INTO Usuarios (Nombre, Correo, Telefono, ClaveHash, Rol, Habilidades, Intereses, Disponibilidad, Saldo) " +
                    "VALUES (@nombre, @correo, @telefono, @hash, @rol, @habilidades, @intereses, @disponibilidad, @bono); " +
                    "INSERT INTO Movimientos (UsuarioId, Horas, Concepto) " +
                    "VALUES (SCOPE_IDENTITY(), @bono, N'Bonificación de bienvenida');",
                    P("@nombre", u.Nombre), P("@correo", u.Correo), P("@telefono", u.Telefono == "" ? null : u.Telefono),
                    P("@hash", hash), P("@rol", u.Rol), P("@habilidades", u.Habilidades),
                    P("@intereses", u.Intereses), P("@disponibilidad", u.Disponibilidad), P("@bono", bono));
                return true;
            });
        }

        // Suma un intento fallido y bloquea la cuenta al llegar al maximo. Devuelve si quedo bloqueada.
        public bool RegistrarIntentoFallido(int id, int maximo)
        {
            return (bool)Escalar(
                "UPDATE Usuarios SET IntentosFallidos = IntentosFallidos + 1, " +
                "Bloqueado = CASE WHEN IntentosFallidos + 1 >= @maximo THEN 1 ELSE Bloqueado END " +
                "OUTPUT INSERTED.Bloqueado WHERE Id = @id",
                P("@maximo", maximo), P("@id", id));
        }

        public void ReiniciarIntentos(int id)
        {
            Ejecutar("UPDATE Usuarios SET IntentosFallidos = 0 WHERE Id = @id", P("@id", id));
        }

        public void CambiarBloqueo(int id, bool bloqueado)
        {
            Ejecutar("UPDATE Usuarios SET Bloqueado = @bloqueado, IntentosFallidos = 0 WHERE Id = @id",
                P("@bloqueado", bloqueado), P("@id", id));
        }
    }
}
