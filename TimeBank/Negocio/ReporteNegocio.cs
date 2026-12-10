using System.Text.Encodings.Web;
using System.Text.Json;
using ClosedXML.Excel;
using TimeBank.Datos;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    public class ReporteNegocio
    {
        private readonly ReporteDAO dao = new ReporteDAO();

        // Indicadores del menu principal del usuario conectado
        public ResumenUsuarioDTO ResumenUsuario()
        {
            UsuarioDTO yo = new UsuarioNegocio().Refrescar();
            return new ResumenUsuarioDTO
            {
                SaldoDisponible = yo.Disponible,
                ServiciosActivos = new ServicioNegocio().ListarMios().Count(s => s.Activo),
                SolicitudesPendientes = new SolicitudNegocio().ListarRecibidas().Count(s => s.Estado == "Pendiente"),
                Reputacion = ValoracionNegocio.Promedio(new ValoracionNegocio().Recibidas())
            };
        }

        public ResumenDTO ResumenGeneral()
        {
            Sesion.ExigirAdmin();
            return dao.ObtenerResumen();
        }

        public List<IntercambioDTO> Intercambios(DateTime desde, DateTime hasta)
        {
            Sesion.ExigirAdmin();
            if (desde.Date > hasta.Date)
                throw new ReglaNegocioException("La fecha inicial no puede ser mayor que la final.");
            return dao.ListarIntercambios(desde.Date, hasta.Date.AddDays(1));
        }

        // Indicadores calculados con LINQ sobre la lista filtrada
        public static IndicadoresDTO Indicadores(List<IntercambioDTO> datos)
        {
            List<int> puntajes = datos.Where(i => i.Puntaje != null).Select(i => i.Puntaje.Value).ToList();
            return new IndicadoresDTO
            {
                Intercambios = datos.Count,
                Horas = datos.Sum(i => i.Horas),
                Participantes = datos.SelectMany(i => new[] { i.Proveedor, i.Solicitante }).Distinct().Count(),
                Satisfaccion = puntajes.Count == 0 ? 0 : Math.Round(puntajes.Average(), 1)
            };
        }

        public static List<KeyValuePair<string, double>> HorasPorCategoria(List<IntercambioDTO> datos)
        {
            return datos.GroupBy(i => i.Categoria)
                        .Select(g => new KeyValuePair<string, double>(g.Key, g.Sum(i => i.Horas)))
                        .OrderByDescending(k => k.Value)
                        .ToList();
        }

        public void ExportarExcel(List<IntercambioDTO> datos, string ruta)
        {
            using XLWorkbook libro = new XLWorkbook();
            IXLWorksheet hoja = libro.Worksheets.Add("Intercambios");
            hoja.Cell(1, 1).InsertTable(datos);
            hoja.Columns().AdjustToContents();
            libro.SaveAs(ruta);
            Auditoria.Registrar("Exportar reporte", "Excel | " + datos.Count + " registros");
        }

        public void ExportarJson(List<IntercambioDTO> datos, string ruta)
        {
            var reporte = new
            {
                Generado = DateTime.Now,
                Indicadores = Indicadores(datos),
                Intercambios = datos
            };
            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // conserva las tildes legibles
            };
            File.WriteAllText(ruta, JsonSerializer.Serialize(reporte, opciones));
            Auditoria.Registrar("Exportar reporte", "JSON | " + datos.Count + " registros");
        }
    }
}
