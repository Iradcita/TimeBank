using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    // Panel exclusivo del administrador (cada accion vuelve a validar el rol en la capa de negocio)
    public partial class FrmAdministrador : FormBase
    {
        private readonly UsuarioNegocio usuarioNegocio = new UsuarioNegocio();
        private readonly CategoriaNegocio categoriaNegocio = new CategoriaNegocio();
        private readonly SolicitudNegocio solicitudNegocio = new SolicitudNegocio();
        private readonly ReporteNegocio reporteNegocio = new ReporteNegocio();

        public FrmAdministrador()
        {
            InitializeComponent();
        }

        private void FrmAdministrador_Load(object sender, EventArgs e)
        {
            Ejecutar(CargarTodo);
        }

        private void CargarTodo()
        {
            ResumenDTO resumen = reporteNegocio.ResumenGeneral();
            tarjetaUsuarios.Valor = resumen.Usuarios.ToString();
            tarjetaServicios.Valor = resumen.ServiciosActivos.ToString();
            tarjetaIntercambios.Valor = resumen.Intercambios.ToString();
            tarjetaHoras.Valor = resumen.HorasCompartidas + " h";

            dgvUsuarios.DataSource = usuarioNegocio.Listar().Select(u => new
            {
                u.Id,
                u.Nombre,
                u.Correo,
                u.Telefono,
                u.Rol,
                Saldo = u.Saldo + " h",
                Estado = u.Bloqueado ? "Bloqueado" : "Activo",
                Registro = u.FechaRegistro.ToString("dd/MM/yyyy")
            }).ToList();

            dgvCategorias.DataSource = categoriaNegocio.Listar();

            dgvIntercambios.DataSource = solicitudNegocio.ListarTodas().Select(s => new
            {
                s.Id,
                s.Servicio,
                s.Proveedor,
                s.Solicitante,
                Horas = s.Horas + " h",
                FechaPropuesta = s.FechaPropuesta.ToString("dd/MM/yyyy"),
                s.Estado
            }).ToList();

            dgvBitacora.DataSource = Auditoria.Listar().Select(b => new
            {
                b.Id,
                Fecha = b.Fecha.ToString("dd/MM/yyyy HH:mm"),
                b.Usuario,
                b.Accion,
                b.Resultado,
                b.Detalle
            }).ToList();
        }

        private void btnBloquear_Click(object sender, EventArgs e)
        {
            Ejecutar(() => { usuarioNegocio.CambiarBloqueo(IdSeleccionado(dgvUsuarios)); CargarTodo(); });
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                txtCategoria.Text = dgvCategorias.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
        }

        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            Ejecutar(() => { categoriaNegocio.Guardar(0, txtCategoria.Text); txtCategoria.Clear(); CargarTodo(); },
                "Categoría agregada.");
        }

        private void btnEditarCategoria_Click(object sender, EventArgs e)
        {
            Ejecutar(() => { categoriaNegocio.Guardar(IdSeleccionado(dgvCategorias), txtCategoria.Text); CargarTodo(); },
                "Categoría actualizada.");
        }

        private void btnEliminarCategoria_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int id = IdSeleccionado(dgvCategorias);
                if (!Confirmar("¿Eliminar la categoría seleccionada?"))
                    return;
                categoriaNegocio.Eliminar(id);
                txtCategoria.Clear();
                CargarTodo();
            });
        }

        private void btnCancelarIntercambio_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int id = IdSeleccionado(dgvIntercambios);
                if (!Confirmar("¿Cancelar este intercambio? Si tenía horas reservadas se liberarán."))
                    return;
                solicitudNegocio.Cancelar(id);
                CargarTodo();
            });
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            using FrmReportes reportes = new FrmReportes();
            reportes.ShowDialog(this);
        }

        private void btnActualizar_Click(object sender, EventArgs e) => Ejecutar(CargarTodo);

        private void btnCerrarSesion_Click(object sender, EventArgs e) => Close();
    }
}
