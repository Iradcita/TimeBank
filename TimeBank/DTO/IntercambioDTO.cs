namespace TimeBank.DTO
{
    // Fila del reporte de intercambios completados (tambien se exporta a Excel y JSON)
    public class IntercambioDTO
    {
        public DateTime Fecha { get; set; }
        public string Servicio { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string Proveedor { get; set; } = "";
        public string Solicitante { get; set; } = "";
        public int Horas { get; set; }
        public int? Puntaje { get; set; }
    }
}
