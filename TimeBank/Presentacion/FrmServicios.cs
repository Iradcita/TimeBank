using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    // CRUD de los servicios propios
    public partial class FrmServicios : FormBase
    {
        private readonly ServicioNegocio negocio = new ServicioNegocio();
        private List<ServicioDTO> servicios = new List<ServicioDTO>();
        private int idEditando = 0; // 0 = servicio nuevo

        public FrmServicios()
        {
            InitializeComponent();
            cboModalidad.Items.AddRange(ServicioNegocio.Modalidades);
            cboDisponibilidad.Items.AddRange(ServicioNegocio.Horarios);
        }

        private void FrmServicios_Load(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                cboCategoria.Items.AddRange(new CategoriaNegocio().Listar().ToArray());
                Cargar();
            });
            Limpiar();
        }

        private void Cargar()
        {
            servicios = negocio.ListarMios();
            dgvServicios.DataSource = servicios.Select(s => new
            {
                s.Id,
                Servicio = s.Nombre,
                s.Categoria,
                Duracion = s.Horas + " h",
                s.Modalidad,
                s.Disponibilidad,
                Estado = s.Activo ? "Activo" : "Inactivo"
            }).ToList();
        }

        private void Limpiar()
        {
            idEditando = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            cboCategoria.SelectedIndex = -1;
            cboModalidad.SelectedIndex = -1;
            cboDisponibilidad.SelectedIndex = -1;
            nudHoras.Value = 1;
            lblModo.Text = "Nuevo servicio";
        }

        // Al hacer clic en una fila se cargan sus datos para editarlos
        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            int id = IdSeleccionado(dgvServicios);
            ServicioDTO s = servicios.First(x => x.Id == id);

            idEditando = s.Id;
            txtNombre.Text = s.Nombre;
            txtDescripcion.Text = s.Descripcion;
            cboCategoria.SelectedItem = cboCategoria.Items.Cast<CategoriaDTO>().FirstOrDefault(c => c.Id == s.CategoriaId);
            cboModalidad.SelectedItem = s.Modalidad;
            cboDisponibilidad.SelectedItem = s.Disponibilidad;
            nudHoras.Value = s.Horas;
            lblModo.Text = "Editando: " + s.Nombre;
        }

        private void btnNuevo_Click(object sender, EventArgs e) => Limpiar();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                ServicioDTO s = new ServicioDTO
                {
                    Id = idEditando,
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                    CategoriaId = (cboCategoria.SelectedItem as CategoriaDTO)?.Id ?? 0,
                    Horas = (int)nudHoras.Value,
                    Modalidad = cboModalidad.Text,
                    Disponibilidad = cboDisponibilidad.Text
                };
                negocio.Guardar(s);
                Limpiar();
                Cargar();
            }, "Servicio guardado.");
        }

        private void btnActivar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int id = IdSeleccionado(dgvServicios);
                negocio.CambiarEstado(id, !servicios.First(s => s.Id == id).Activo);
                Cargar();
            });
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int id = IdSeleccionado(dgvServicios);
                if (!Confirmar("¿Eliminar el servicio \"" + servicios.First(s => s.Id == id).Nombre + "\"?"))
                    return;
                string resultado = negocio.Eliminar(id);
                Limpiar();
                Cargar();
                MessageBox.Show(resultado, "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }
    }
}
