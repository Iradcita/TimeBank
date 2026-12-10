namespace TimeBank.DTO
{
    public class ServicioDTO
    {
        private int horas = 1;

        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Proveedor { get; set; } = "";
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Modalidad { get; set; } = "";
        public string Disponibilidad { get; set; } = "";
        public bool Activo { get; set; } = true;
        public double Reputacion { get; set; }
        public int Valoraciones { get; set; }
        public int Compatibilidad { get; set; }

        // Encapsulamiento: la propiedad controla que la duracion sea valida
        public int Horas
        {
            get => horas;
            set
            {
                if (value < 1 || value > 8)
                    throw new ReglaNegocioException("La duración debe estar entre 1 y 8 horas.");
                horas = value;
            }
        }
    }
}
