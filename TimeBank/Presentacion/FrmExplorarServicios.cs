using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmExplorarServicios : FormBase
    {
        private readonly ServicioNegocio servicioNegocio = new ServicioNegocio();
        private readonly SolicitudNegocio solicitudNegocio = new SolicitudNegocio();
        private List<ServicioDTO> servicios = new List<ServicioDTO>();

        public FrmExplorarServicios()
        {
            InitializeComponent();
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = DateTime.Today.AddDays(1);
        }

        private void FrmExplorarServicios_Load(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                cboCategoria.Items.Add("Todas");
                cboCategoria.Items.AddRange(new CategoriaNegocio().Listar().ToArray());
                cboCategoria.SelectedIndex = 0;
                Cargar();
            });
        }

        // Trae los servicios ya ordenados por compatibilidad
        private void Cargar()
        {
            servicios = servicioNegocio.Recomendar();
            lblSaldo.Text = "Tu saldo disponible: " + Sesion.Actual.Disponible + " h";
            Filtrar();
        }

        // Filtro en memoria con LINQ (texto y categoria)
        private void Filtrar()
        {
            string texto = txtBuscar.Text.Trim();
            string categoria = cboCategoria.SelectedIndex > 0 ? cboCategoria.Text : "";

            dgvServicios.DataSource = servicios
                .Where(s => texto == "" || ServicioNegocio.Contiene(s.Nombre + " " + s.Descripcion + " " + s.Proveedor, texto))
                .Where(s => categoria == "" || s.Categoria == categoria)
                .Select(s => new
                {
                    s.Id,
                    Servicio = s.Nombre,
                    s.Proveedor,
                    s.Categoria,
                    Horas = s.Horas + " h",
                    s.Disponibilidad,
                    Reputacion = s.Valoraciones == 0 ? "Nuevo" : s.Reputacion.ToString("0.0"),
                    Compatibilidad = s.Compatibilidad + "%"
                })
                .ToList();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e) => Filtrar();

        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e) => Filtrar();

        private void btnSolicitar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int id = IdSeleccionado(dgvServicios);
                ServicioDTO servicio = servicios.First(s => s.Id == id);
                solicitudNegocio.Solicitar(servicio, dtpFecha.Value);
                MessageBox.Show("Solicitud enviada a " + servicio.Proveedor + ". Las horas se reservarán cuando la acepte.",
                    "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cargar();
            });
        }
    }
}
