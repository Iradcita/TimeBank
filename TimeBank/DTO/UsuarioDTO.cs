namespace TimeBank.DTO
{
    // Datos de un usuario. El hash de la contrasena NO viaja en este objeto.
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Rol { get; set; } = "Usuario";
        public string Habilidades { get; set; } = "";
        public string Intereses { get; set; } = "";
        public string Disponibilidad { get; set; } = "";
        public int Saldo { get; set; }
        public int Reservado { get; set; }
        public bool Bloqueado { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Propiedad calculada de solo lectura: horas que se pueden usar
        public int Disponible => Saldo - Reservado;
    }
}
