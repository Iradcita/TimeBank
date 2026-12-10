namespace TimeBank.DTO
{
    // Error esperado (dato invalido o regla incumplida). Su mensaje se le muestra al usuario.
    // Esta en la carpeta DTO porque la usan todas las capas.
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }
    }
}
