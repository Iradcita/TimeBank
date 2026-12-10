using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    // Menu principal del usuario regular
    public partial class FrmDashboard : FormBase
    {
        private readonly ReporteNegocio reportes = new ReporteNegocio();
        private readonly BilleteraNegocio billetera = new BilleteraNegocio();

        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        private void Cargar()
        {
            Ejecutar(() =>
            {
                ResumenUsuarioDTO resumen = reportes.ResumenUsuario();
                lblBienvenida.Text = "Hola, " + Sesion.Actual.Nombre;
                tarjetaSaldo.Valor = resumen.SaldoDisponible + " h";
                tarjetaServicios.Valor = resumen.ServiciosActivos.ToString();
                tarjetaSolicitudes.Valor = resumen.SolicitudesPendientes.ToString();
                tarjetaReputacion.Valor = resumen.Reputacion == 0 ? "Sin datos" : resumen.Reputacion.ToString("0.0") + " / 5";
                graficoActividad.Mostrar(billetera.ActividadMensual());
            });
        }

        // Abre una pantalla y al cerrarla actualiza los indicadores
        private void Abrir(Form pantalla)
        {
            using (pantalla)
                pantalla.ShowDialog(this);
            Cargar();
        }

        private void btnExplorar_Click(object sender, EventArgs e) => Abrir(new FrmExplorarServicios());

        private void btnMisServicios_Click(object sender, EventArgs e) => Abrir(new FrmServicios());

        private void btnSolicitudes_Click(object sender, EventArgs e) => Abrir(new FrmSolicitudes());

        private void btnBilletera_Click(object sender, EventArgs e) => Abrir(new FrmBilletera());

        private void btnValoraciones_Click(object sender, EventArgs e) => Abrir(new FrmValoraciones());

        private void btnCerrarSesion_Click(object sender, EventArgs e) => Close();
    }
}
