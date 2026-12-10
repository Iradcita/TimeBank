namespace TimeBank.DTO
{
    public class MovimientoDTO
    {
        public int Id { get; set; }
        public int? SolicitudId { get; set; }
        public int Horas { get; set; }
        public string Concepto { get; set; } = "";
        public DateTime Fecha { get; set; }
    }
}
