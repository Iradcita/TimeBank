using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    public class CategoriaNegocio
    {
        private readonly CategoriaDAO dao = new CategoriaDAO();

        public List<CategoriaDTO> Listar() => dao.Listar();

        // id = 0 crea una categoria nueva; otro valor la actualiza
        public void Guardar(int id, string nombre)
        {
            Sesion.ExigirAdmin();
            nombre = Validador.Texto(nombre, "nombre", 50);
            if (dao.Existe(nombre, id))
                throw new ReglaNegocioException("Ya existe una categoría con ese nombre.");

            if (id == 0)
                dao.Insertar(nombre);
            else
                dao.Actualizar(id, nombre);
            Auditoria.Registrar(id == 0 ? "Agregar categoría" : "Editar categoría", nombre);
        }

        public void Eliminar(int id)
        {
            Sesion.ExigirAdmin();
            if (dao.TieneServicios(id))
                throw new ReglaNegocioException("No se puede eliminar: hay servicios registrados en esta categoría.");
            dao.Eliminar(id);
            Auditoria.Registrar("Eliminar categoría", "Id " + id);
        }
    }
}
