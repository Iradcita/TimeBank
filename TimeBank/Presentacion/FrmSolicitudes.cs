using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmSolicitudes : FormBase
    {
        private readonly SolicitudNegocio negocio = new SolicitudNegocio();

        public FrmSolicitudes()
        {
            InitializeComponent();
        }

        private void FrmSolicitudes_Load(object sender, EventArgs e)
        {
            Ejecutar(Cargar);
        }

        // Recibidas: soy el proveedor. Enviadas: soy el solicitante.
        private void Cargar()
        {
            bool recibidas = rbRecibidas.Checked;
            List<SolicitudDTO> lista = recibidas ? negocio.ListarRecibidas() : negocio.ListarEnviadas();

            dgvSolicitudes.DataSource = lista.Select(s => new
            {
                s.Id,
                Usuario = recibidas ? s.Solicitante : s.Proveedor,
                s.Servicio,
                Horas = s.Horas + " h",
                FechaPropuesta = s.FechaPropuesta.ToString("dd/MM/yyyy"),
                s.Estado,
                Confirmaciones = (s.ConfirmaSolicitante ? 1 : 0) + (s.ConfirmaProveedor ? 1 : 0) + " de 2"
            }).ToList();
        }

        private void rbRecibidas_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRecibidas.Checked)
                Ejecutar(Cargar);
        }

        private void rbEnviadas_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEnviadas.Checked)
                Ejecutar(Cargar);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => { negocio.Aceptar(IdSeleccionado(dgvSolicitudes)); Cargar(); },
                "Solicitud aceptada. Se reservaron las horas del solicitante.");
        }

        private void btnRechazar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => { negocio.Rechazar(IdSeleccionado(dgvSolicitudes)); Cargar(); },
                "Solicitud rechazada.");
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                bool completada = negocio.Confirmar(IdSeleccionado(dgvSolicitudes));
                Cargar();
                MessageBox.Show(completada
                        ? "¡Intercambio completado! Las horas se transfirieron a la billetera del proveedor."
                        : "Confirmación registrada. Falta que la otra parte confirme.",
                    "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (!Confirmar("¿Cancelar la solicitud seleccionada?"))
                    return;
                negocio.Cancelar(IdSeleccionado(dgvSolicitudes));
                Cargar();
            });
        }
    }
}
