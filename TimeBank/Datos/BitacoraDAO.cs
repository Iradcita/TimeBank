using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class BitacoraDAO : DAOBase
    {
        public void Insertar(BitacoraDTO b)
        {
            Ejecutar("INSERT INTO Bitacora (Usuario, Accion, Detalle, Resultado) VALUES (@usuario, @accion, @detalle, @resultado)",
                P("@usuario", b.Usuario), P("@accion", b.Accion), P("@detalle", b.Detalle), P("@resultado", b.Resultado));
        }

        public List<BitacoraDTO> Listar()
        {
            return Consultar("SELECT TOP 300 Id, Fecha, Usuario, Accion, Detalle, Resultado FROM Bitacora ORDER BY Fecha DESC, Id DESC",
                l => new BitacoraDTO
                {
                    Id = (int)l["Id"],
                    Fecha = (DateTime)l["Fecha"],
                    Usuario = (string)l["Usuario"],
                    Accion = (string)l["Accion"],
                    Detalle = Texto(l, "Detalle"),
                    Resultado = (string)l["Resultado"]
                });
        }
    }
}
