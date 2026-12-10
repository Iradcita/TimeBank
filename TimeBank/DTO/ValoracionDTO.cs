namespace TimeBank.DTO
{
    public class ValoracionDTO
    {
        private int puntaje = 5;

        public int Id { get; set; }
        public int SolicitudId { get; set; }
        public string Servicio { get; set; } = "";
        public string Evaluador { get; set; } = "";
        public string Comentario { get; set; } = "";
        public DateTime Fecha { get; set; }

        // Encapsulamiento: solo acepta calificaciones de 1 a 5
        public int Puntaje
        {
            get => puntaje;
            set
            {
                if (value < 1 || value > 5)
                    throw new ReglaNegocioException("La calificación debe estar entre 1 y 5.");
                puntaje = value;
            }
        }
    }
}
