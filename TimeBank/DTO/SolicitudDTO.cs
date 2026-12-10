namespace TimeBank.DTO
{
    public class SolicitudDTO
    {
        public int Id { get; set; }
        public int ServicioId { get; set; }
        public string Servicio { get; set; } = "";
        public int ProveedorId { get; set; }
        public string Proveedor { get; set; } = "";
        public int SolicitanteId { get; set; }
        public string Solicitante { get; set; } = "";
        public int Horas { get; set; }
        public DateTime FechaPropuesta { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public bool ConfirmaSolicitante { get; set; }
        public bool ConfirmaProveedor { get; set; }

        // Texto para mostrar en el ComboBox de valoraciones
        public string Descripcion => Servicio + " | " + Proveedor + " (" + FechaPropuesta.ToString("dd/MM/yyyy") + ")";
    }
}
