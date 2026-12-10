namespace TimeBank.DTO
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";

        // Texto que muestran los ComboBox
        public override string ToString() => Nombre;
    }
}
