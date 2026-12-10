using TimeBank.DTO;

namespace TimeBank.Datos
{
    public class CategoriaDAO : DAOBase
    {
        public List<CategoriaDTO> Listar()
        {
            return Consultar("SELECT Id, Nombre FROM Categorias ORDER BY Nombre",
                l => new CategoriaDTO { Id = (int)l["Id"], Nombre = (string)l["Nombre"] });
        }

        // Revisa si el nombre ya esta usado por otra categoria
        public bool Existe(string nombre, int idExcluido)
        {
            return (int)Escalar("SELECT COUNT(*) FROM Categorias WHERE Nombre = @nombre AND Id <> @id",
                P("@nombre", nombre), P("@id", idExcluido)) > 0;
        }

        public bool TieneServicios(int id)
        {
            return (int)Escalar("SELECT COUNT(*) FROM Servicios WHERE CategoriaId = @id", P("@id", id)) > 0;
        }

        public void Insertar(string nombre)
        {
            Ejecutar("INSERT INTO Categorias (Nombre) VALUES (@nombre)", P("@nombre", nombre));
        }

        public void Actualizar(int id, string nombre)
        {
            Ejecutar("UPDATE Categorias SET Nombre = @nombre WHERE Id = @id", P("@nombre", nombre), P("@id", id));
        }

        public void Eliminar(int id)
        {
            Ejecutar("DELETE FROM Categorias WHERE Id = @id", P("@id", id));
        }
    }
}
