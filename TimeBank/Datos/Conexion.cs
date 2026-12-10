using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace TimeBank.Datos
{
    // Entrega conexiones a SQL Server con la cadena leida de configuracion.json
    public static class Conexion
    {
        private static string cadena = "";

        public static void Cargar(string rutaArchivo)
        {
            using JsonDocument json = JsonDocument.Parse(File.ReadAllText(rutaArchivo));
            cadena = json.RootElement.GetProperty("CadenaConexion").GetString();
        }

        public static SqlConnection Obtener()
        {
            return new SqlConnection(cadena);
        }
    }
}
