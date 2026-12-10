using Microsoft.Data.SqlClient;

namespace TimeBank.Datos
{
    // Clase base de todos los DAO. Concentra la apertura de conexiones y la ejecucion
    // de comandos. Los valores SIEMPRE viajan como parametros (@nombre), nunca
    // concatenados en el texto SQL: asi se evita la inyeccion SQL.
    public abstract class DAOBase
    {
        protected static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        // Ejecuta un SELECT y convierte cada fila en un objeto
        protected static List<T> Consultar<T>(string sql, Func<SqlDataReader, T> convertir, params SqlParameter[] parametros)
        {
            List<T> lista = new List<T>();
            using SqlConnection conexion = Conexion.Obtener();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddRange(parametros);
            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
                lista.Add(convertir(lector));
            return lista;
        }

        // INSERT, UPDATE o DELETE; devuelve las filas afectadas
        protected static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using SqlConnection conexion = Conexion.Obtener();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddRange(parametros);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        // Devuelve un unico valor (COUNT, SUM, etc.)
        protected static object Escalar(string sql, params SqlParameter[] parametros)
        {
            using SqlConnection conexion = Conexion.Obtener();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddRange(parametros);
            conexion.Open();
            return comando.ExecuteScalar();
        }

        // Igual que Ejecutar, pero dentro de una transaccion ya abierta
        protected static int Ejecutar(SqlTransaction transaccion, string sql, params SqlParameter[] parametros)
        {
            using SqlCommand comando = new SqlCommand(sql, transaccion.Connection, transaccion);
            comando.Parameters.AddRange(parametros);
            return comando.ExecuteNonQuery();
        }

        // Ejecuta varios pasos como una sola unidad: si los pasos devuelven true se
        // confirma todo (Commit); si devuelven false o hay un error se deshace todo (Rollback)
        protected static bool EnTransaccion(Func<SqlTransaction, bool> pasos)
        {
            SqlConnection conexion = Conexion.Obtener();
            SqlTransaction transaccion = null;
            try
            {
                conexion.Open();
                transaccion = conexion.BeginTransaction();
                if (pasos(transaccion))
                {
                    transaccion.Commit();
                    return true;
                }
                transaccion.Rollback();
                return false;
            }
            catch
            {
                if (transaccion?.Connection != null)
                    transaccion.Rollback();
                throw;
            }
            finally
            {
                // La conexion se cierra siempre, haya error o no
                conexion.Close();
            }
        }

        // Lee una columna de texto que puede venir en NULL
        protected static string Texto(SqlDataReader lector, string columna)
        {
            return lector[columna] as string ?? "";
        }
    }
}
