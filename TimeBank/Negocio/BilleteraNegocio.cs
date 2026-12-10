using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    // Creditos de tiempo (horas), no dinero real
    public class BilleteraNegocio
    {
        private static readonly string[] Meses = { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };

        private readonly MovimientoDAO dao = new MovimientoDAO();

        public List<MovimientoDTO> Movimientos() => dao.ListarPorUsuario(Sesion.Actual.Id);

        public static int HorasGanadas(List<MovimientoDTO> movimientos) =>
            movimientos.Where(m => m.Horas > 0).Sum(m => m.Horas);

        public static int HorasUsadas(List<MovimientoDTO> movimientos) =>
            -movimientos.Where(m => m.Horas < 0).Sum(m => m.Horas);

        // Horas intercambiadas (dadas + recibidas) en cada uno de los ultimos 6 meses
        public List<KeyValuePair<string, double>> ActividadMensual()
        {
            DateTime inicio = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
            List<MovimientoDTO> intercambios = Movimientos()
                .Where(m => m.SolicitudId != null && m.Fecha >= inicio)
                .ToList();

            return Enumerable.Range(0, 6)
                .Select(i => inicio.AddMonths(i))
                .Select(mes => new KeyValuePair<string, double>(
                    Meses[mes.Month - 1],
                    intercambios.Where(m => m.Fecha.Year == mes.Year && m.Fecha.Month == mes.Month)
                                .Sum(m => Math.Abs(m.Horas))))
                .ToList();
        }
    }
}
