using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmValoraciones : FormBase
    {
        private readonly ValoracionNegocio negocio = new ValoracionNegocio();

        public FrmValoraciones()
        {
            InitializeComponent();
        }

        private RadioButton[] Estrellas => new[] { rb1, rb2, rb3, rb4, rb5 };

        private void FrmValoraciones_Load(object sender, EventArgs e)
        {
            // Los RadioButton se ven como botones [1] [2] [3] [4] [5]
            foreach (RadioButton rb in Estrellas)
            {
                rb.FlatStyle = FlatStyle.Flat;
                rb.FlatAppearance.BorderColor = Verde;
                rb.FlatAppearance.CheckedBackColor = Verde;
                rb.CheckedChanged += (s, ev) => ((RadioButton)s).ForeColor = ((RadioButton)s).Checked ? Color.White : Verde;
            }
            Ejecutar(Cargar);
        }

        private void Cargar()
        {
            cboPendientes.DisplayMember = "Descripcion";
            cboPendientes.ValueMember = "Id";
            cboPendientes.DataSource = negocio.PendientesPorValorar();

            List<ValoracionDTO> recibidas = negocio.Recibidas();
            double promedio = ValoracionNegocio.Promedio(recibidas);
            lblPromedio.Text = recibidas.Count == 0
                ? "Aún no tienes valoraciones"
                : "Promedio: " + promedio.ToString("0.0") + " / 5  (" + recibidas.Count +
                  (recibidas.Count == 1 ? " valoración)" : " valoraciones)");

            dgvRecibidas.DataSource = recibidas.Select(v => new
            {
                v.Id,
                Fecha = v.Fecha.ToString("dd/MM/yyyy"),
                v.Servicio,
                De = v.Evaluador,
                Calificacion = new string('★', v.Puntaje) + new string('☆', 5 - v.Puntaje),
                v.Comentario
            }).ToList();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (cboPendientes.SelectedValue == null)
                    throw new ReglaNegocioException("No tienes intercambios completados pendientes de valorar.");
                RadioButton elegido = Estrellas.FirstOrDefault(rb => rb.Checked)
                    ?? throw new ReglaNegocioException("Seleccione una calificación de 1 a 5.");

                negocio.Registrar((int)cboPendientes.SelectedValue, int.Parse(elegido.Text), txtComentario.Text);
                txtComentario.Clear();
                elegido.Checked = false;
                Cargar();
            }, "¡Gracias! Tu valoración fue registrada.");
        }
    }
}
