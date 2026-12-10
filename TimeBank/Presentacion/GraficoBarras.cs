using System.Drawing.Drawing2D;

namespace TimeBank.Presentacion
{
    // Grafico de barras sencillo dibujado con GDI+ (una sola serie, valor encima de cada barra)
    public class GraficoBarras : Control
    {
        private List<KeyValuePair<string, double>> datos = new List<KeyValuePair<string, double>>();

        public GraficoBarras()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void Mostrar(List<KeyValuePair<string, double>> valores)
        {
            datos = valores;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (datos.Count == 0 || datos.All(d => d.Value == 0))
            {
                TextRenderer.DrawText(g, "Sin datos para mostrar", Font, ClientRectangle, Color.Gray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            const int margen = 20;
            const int altoTexto = 24;
            double maximo = datos.Max(d => d.Value);
            float anchoEspacio = (float)(Width - margen * 2) / datos.Count;
            float anchoBarra = Math.Min(anchoEspacio * 0.6f, 70);
            float altoMaximo = Height - margen - altoTexto * 2;
            float baseY = Height - altoTexto;

            using SolidBrush pincel = new SolidBrush(FormBase.Verde);
            using Pen lineaBase = new Pen(Color.FromArgb(210, 216, 222));
            g.DrawLine(lineaBase, margen, baseY, Width - margen, baseY);

            for (int i = 0; i < datos.Count; i++)
            {
                float alto = (float)(datos[i].Value / maximo * altoMaximo);
                float x = margen + i * anchoEspacio + (anchoEspacio - anchoBarra) / 2;
                Rectangle zona = new Rectangle((int)(margen + i * anchoEspacio), 0, (int)anchoEspacio, altoTexto);

                if (alto > 0)
                {
                    using GraphicsPath barra = BarraRedondeada(x, baseY - alto, anchoBarra, alto);
                    g.FillPath(pincel, barra);
                }

                // Valor encima de la barra y nombre debajo de la linea base
                zona.Y = (int)(baseY - alto - altoTexto);
                TextRenderer.DrawText(g, datos[i].Value.ToString("0.#"), Font, zona, FormBase.Azul,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
                zona.Y = (int)baseY;
                TextRenderer.DrawText(g, datos[i].Key, Font, zona, Color.FromArgb(90, 100, 110),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Rectangulo con las esquinas superiores redondeadas
        private static GraphicsPath BarraRedondeada(float x, float y, float ancho, float alto)
        {
            float radio = Math.Min(4, alto);
            GraphicsPath ruta = new GraphicsPath();
            ruta.AddArc(x, y, radio * 2, radio * 2, 180, 90);
            ruta.AddArc(x + ancho - radio * 2, y, radio * 2, radio * 2, 270, 90);
            ruta.AddLine(x + ancho, y + alto, x, y + alto);
            ruta.CloseFigure();
            return ruta;
        }
    }
}
