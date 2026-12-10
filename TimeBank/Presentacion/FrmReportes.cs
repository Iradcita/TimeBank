using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmReportes : FormBase
    {
        private readonly ReporteNegocio negocio = new ReporteNegocio();
        private List<IntercambioDTO> datos = new List<IntercambioDTO>();

        public FrmReportes()
        {
            InitializeComponent();
            dtpDesde.Value = DateTime.Today.AddMonths(-6);
            dtpHasta.Value = DateTime.Today;
        }

        private void FrmReportes_Load(object sender, EventArgs e) => Ejecutar(Generar);

        private void btnGenerar_Click(object sender, EventArgs e) => Ejecutar(Generar);

        private void Generar()
        {
            datos = negocio.Intercambios(dtpDesde.Value, dtpHasta.Value);
            IndicadoresDTO indicadores = ReporteNegocio.Indicadores(datos);

            tarjetaIntercambios.Valor = indicadores.Intercambios.ToString();
            tarjetaHoras.Valor = indicadores.Horas + " h";
            tarjetaParticipantes.Valor = indicadores.Participantes.ToString();
            tarjetaSatisfaccion.Valor = indicadores.Satisfaccion == 0 ? "-" : indicadores.Satisfaccion.ToString("0.0") + " / 5";

            graficoCategorias.Mostrar(ReporteNegocio.HorasPorCategoria(datos));
            dgvDetalle.DataSource = datos.Select(i => new
            {
                Fecha = i.Fecha.ToString("dd/MM/yyyy"),
                i.Servicio,
                Horas = i.Horas + " h",
                Calificacion = i.Puntaje?.ToString() ?? "-"
            }).ToList();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            Exportar("Libro de Excel (*.xlsx)|*.xlsx", "reporte_timebank.xlsx", ruta => negocio.ExportarExcel(datos, ruta));
        }

        private void btnJson_Click(object sender, EventArgs e)
        {
            Exportar("Archivo JSON (*.json)|*.json", "reporte_timebank.json", ruta => negocio.ExportarJson(datos, ruta));
        }

        private void Exportar(string filtro, string nombreSugerido, Action<string> guardar)
        {
            if (datos.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar en el rango seleccionado.", "TimeBank",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialogo = new SaveFileDialog { Filter = filtro, FileName = nombreSugerido };
            if (dialogo.ShowDialog(this) == DialogResult.OK)
                Ejecutar(() => guardar(dialogo.FileName), "Reporte exportado en:\n" + dialogo.FileName);
        }
    }
}
