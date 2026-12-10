namespace TimeBank.DTO
{
    public class BitacoraDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; } = "";
        public string Accion { get; set; } = "";
        public string Detalle { get; set; } = "";
        public string Resultado { get; set; } = "";
    }
}
