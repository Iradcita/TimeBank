using System.Text.RegularExpressions;
using TimeBank.DTO;

namespace TimeBank.Negocio
{
    // Validacion de datos de entrada: evita valores vacios, demasiado largos o con formato incorrecto
    public static class Validador
    {
        public static string Texto(string valor, string campo, int maximo, bool obligatorio = true)
        {
            string limpio = (valor ?? "").Trim();
            if (obligatorio && limpio.Length == 0)
                throw new ReglaNegocioException($"El campo {campo} es obligatorio.");
            if (limpio.Length > maximo)
                throw new ReglaNegocioException($"El campo {campo} admite como máximo {maximo} caracteres.");
            if (limpio.IndexOfAny(new[] { '<', '>' }) >= 0)
                throw new ReglaNegocioException($"El campo {campo} contiene caracteres no permitidos.");
            return limpio;
        }

        public static string Nombre(string valor)
        {
            string nombre = Texto(valor, "nombre", 80);
            if (!Regex.IsMatch(nombre, @"^[\p{L} .'-]+$"))
                throw new ReglaNegocioException("El nombre solo puede contener letras y espacios.");
            return nombre;
        }

        public static string Correo(string valor)
        {
            string correo = Texto(valor, "correo", 100).ToLowerInvariant();
            if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[a-z]{2,}$"))
                throw new ReglaNegocioException("El correo no tiene un formato válido.");
            return correo;
        }

        public static string Telefono(string valor)
        {
            string telefono = (valor ?? "").Trim();
            if (telefono != "" && !Regex.IsMatch(telefono, @"^\d{8}$"))
                throw new ReglaNegocioException("El teléfono debe tener 8 dígitos.");
            return telefono;
        }

        public static void Clave(string clave, string confirmacion)
        {
            if (clave.Length < 8 || clave.Length > 64 || !clave.Any(char.IsLetter) || !clave.Any(char.IsDigit))
                throw new ReglaNegocioException("La contraseña debe tener entre 8 y 64 caracteres e incluir letras y números.");
            if (clave != confirmacion)
                throw new ReglaNegocioException("Las contraseñas no coinciden.");
        }
    }
}
