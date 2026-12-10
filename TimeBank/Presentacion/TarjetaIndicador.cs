using System.ComponentModel;

namespace TimeBank.Presentacion
{
    // Tarjeta blanca con un titulo pequeno y un valor grande (Saldo, Reputacion, etc.)
    public class TarjetaIndicador : UserControl
    {
        private readonly Label lblTitulo = new Label();
        private readonly Label lblValor = new Label();

        public TarjetaIndicador()
        {
            BackColor = Color.White;
            Size = new Size(200, 90);

            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(14, 12);
            lblTitulo.ForeColor = Color.FromArgb(90, 100, 110);
            lblTitulo.Text = "Título";

            lblValor.AutoSize = true;
            lblValor.Location = new Point(12, 36);
            lblValor.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValor.ForeColor = FormBase.Verde;
            lblValor.Text = "0";

            Controls.Add(lblTitulo);
            Controls.Add(lblValor);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Titulo
        {
            get => lblTitulo.Text;
            set => lblTitulo.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Valor
        {
            get => lblValor.Text;
            set => lblValor.Text = value;
        }
    }
}
