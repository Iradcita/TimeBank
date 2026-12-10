using TimeBank.DTO;
using TimeBank.Negocio;

namespace TimeBank.Presentacion
{
    // Formulario base: colores del diseño, encabezado "TimeBank | titulo" y
    // manejo comun de errores. Todas las pantallas heredan de esta clase.
    public class FormBase : Form
    {
        public static readonly Color Azul = Color.FromArgb(24, 52, 74);
        public static readonly Color Verde = Color.FromArgb(25, 140, 130);
        public static readonly Color Fondo = Color.FromArgb(238, 242, 246);

        // Encabezados con tilde para las columnas de las tablas
        private static readonly Dictionary<string, string> Encabezados = new Dictionary<string, string>
        {
            ["Categoria"] = "Categoría", ["Descripcion"] = "Descripción", ["Duracion"] = "Duración",
            ["Reputacion"] = "Reputación", ["Telefono"] = "Teléfono", ["Accion"] = "Acción",
            ["Calificacion"] = "Calificación", ["FechaPropuesta"] = "Fecha propuesta"
        };

        private readonly Label lblEncabezado = new Label();

        public FormBase()
        {
            BackColor = Fondo;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            lblEncabezado.Dock = DockStyle.Top;
            lblEncabezado.Height = 55;
            lblEncabezado.BackColor = Azul;
            lblEncabezado.ForeColor = Color.White;
            lblEncabezado.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEncabezado.Padding = new Padding(20, 0, 0, 0);
            lblEncabezado.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(lblEncabezado);
        }

        protected override void OnLoad(EventArgs e)
        {
            lblEncabezado.Text = "TimeBank  |  " + Text;
            AplicarEstilo(Controls);
            base.OnLoad(e);
        }

        // Ejecuta una accion con manejo de errores. Devuelve true si salio bien.
        protected bool Ejecutar(Action accion, string mensajeExito = null)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                accion();
                if (mensajeExito != null)
                    MessageBox.Show(mensajeExito, "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (ReglaNegocioException ex)
            {
                // Error esperado: se muestra el mensaje tal cual
                MessageBox.Show(ex.Message, "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                Auditoria.RegistrarError(Text, ex);
                MessageBox.Show("No se pudo guardar el archivo. Verifique que no esté abierto en otro programa.",
                    "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Error inesperado: el detalle va a la bitacora, no a la pantalla
                Auditoria.RegistrarError(Text, ex);
                MessageBox.Show("Ocurrió un error inesperado. Verifique la conexión con la base de datos e intente de nuevo.",
                    "TimeBank", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            return false;
        }

        protected static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(mensaje, "TimeBank", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Id de la fila seleccionada en una tabla (la columna Id existe pero esta oculta)
        protected static int IdSeleccionado(DataGridView tabla)
        {
            if (tabla.CurrentRow == null)
                throw new ReglaNegocioException("Seleccione un registro de la tabla.");
            return Convert.ToInt32(tabla.CurrentRow.Cells["Id"].Value);
        }

        // Da el mismo estilo a botones, etiquetas y tablas de todo el formulario
        private void AplicarEstilo(Control.ControlCollection controles)
        {
            foreach (Control c in controles)
            {
                if (c is Button boton)
                {
                    bool secundario = (boton.Tag as string) == "secundario";
                    boton.FlatStyle = FlatStyle.Flat;
                    boton.FlatAppearance.BorderSize = secundario ? 1 : 0;
                    boton.FlatAppearance.BorderColor = Verde;
                    boton.BackColor = secundario ? Color.White : Verde;
                    boton.ForeColor = secundario ? Verde : Color.White;
                    boton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                    boton.Cursor = Cursors.Hand;
                }
                else if (c is Label etiqueta && etiqueta.ForeColor == SystemColors.ControlText)
                {
                    etiqueta.ForeColor = Azul;
                }
                else if (c is DataGridView tabla)
                {
                    EstiloTabla(tabla);
                }

                if (c.HasChildren)
                    AplicarEstilo(c.Controls);
            }
        }

        private static void EstiloTabla(DataGridView tabla)
        {
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.AllowUserToResizeRows = false;
            tabla.MultiSelect = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.RowHeadersVisible = false;
            tabla.BackgroundColor = Color.White;
            tabla.BorderStyle = BorderStyle.None;
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Azul;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Azul;
            tabla.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = 34;
            tabla.RowTemplate.Height = 30;
            tabla.AlternatingRowsDefaultCellStyle.BackColor = Fondo;
            tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 226);
            tabla.DefaultCellStyle.SelectionForeColor = Azul;

            // Cada vez que se cargan datos se ajustan las columnas
            tabla.DataBindingComplete += (s, e) => AjustarColumnas(tabla);
        }

        // Oculta el Id, pone tildes a los encabezados y reparte el ancho de la tabla
        // en proporcion al contenido de cada columna
        private static void AjustarColumnas(DataGridView tabla)
        {
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                if (columna.Name == "Id")
                {
                    columna.Visible = false;
                    continue;
                }
                if (Encabezados.TryGetValue(columna.Name, out string texto))
                    columna.HeaderText = texto;

                // Las tablas de pestanas que aun no se muestran se ajustan cuando aparecen
                if (tabla.IsHandleCreated)
                    columna.FillWeight = Math.Max(40, columna.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true));
            }
        }
    }
}
