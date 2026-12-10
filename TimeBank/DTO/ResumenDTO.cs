namespace TimeBank.DTO
{
    // Indicadores generales del panel de administracion
    public class ResumenDTO
    {
        public int Usuarios { get; set; }
        public int ServiciosActivos { get; set; }
        public int Intercambios { get; set; }
        public int HorasCompartidas { get; set; }
    }

    // Indicadores del menu principal de un usuario
    public class ResumenUsuarioDTO
    {
        public int SaldoDisponible { get; set; }
        public int ServiciosActivos { get; set; }
        public int SolicitudesPendientes { get; set; }
        public double Reputacion { get; set; }
    }

    // Indicadores del reporte, calculados con LINQ sobre los intercambios filtrados
    public class IndicadoresDTO
    {
        public int Intercambios { get; set; }
        public int Horas { get; set; }
        public int Participantes { get; set; }
        public double Satisfaccion { get; set; }
    }
}
