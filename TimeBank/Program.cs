using TimeBank.Datos;
using TimeBank.Presentacion;

namespace TimeBank
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // La cadena de conexion se lee de un archivo JSON para no dejarla fija en el codigo
                Conexion.Cargar(Path.Combine(AppContext.BaseDirectory, "configuracion.json"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo leer configuracion.json: " + ex.Message, "TimeBank",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmLogin());
        }
    }
}
