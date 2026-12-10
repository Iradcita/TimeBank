using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    public partial class FrmBilletera : FormBase
    {
        private readonly BilleteraNegocio negocio = new BilleteraNegocio();

        public FrmBilletera()
        {
            InitializeComponent();
        }

        private void FrmBilletera_Load(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                UsuarioDTO yo = new UsuarioNegocio().Refrescar();
                List<MovimientoDTO> movimientos = negocio.Movimientos();

                lblSaldo.Text = yo.Disponible + " horas";
                lblDetalle.Text = "Ganadas: " + BilleteraNegocio.HorasGanadas(movimientos) + " h   |   " +
                                  "Usadas: " + BilleteraNegocio.HorasUsadas(movimientos) + " h";
                lblReservadas.Text = "Reservadas: " + yo.Reservado + " h";

                dgvMovimientos.DataSource = movimientos.Select(m => new
                {
                    m.Id,
                    Fecha = m.Fecha.ToString("dd/MM/yyyy"),
                    Movimiento = m.Concepto,
                    Horas = (m.Horas > 0 ? "+" : "") + m.Horas + " h"
                }).ToList();
            });
        }
    }
}
