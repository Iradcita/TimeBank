using System.Security.Cryptography;

namespace TimeBank.Negocio
{
    // Proteccion de contrasenas con PBKDF2 (SHA-256) y una sal aleatoria por usuario.
    // En la base solo se guarda "sal:hash"; la contrasena original no se puede recuperar.
    public static class Seguridad
    {
        private const int Iteraciones = 100000;
        private const int BytesSal = 16;
        private const int BytesHash = 32;

        public static string GenerarHash(string clave)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(BytesSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, BytesHash);
            return Convert.ToBase64String(sal) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerificarClave(string clave, string guardado)
        {
            string[] partes = guardado.Split(':');
            if (partes.Length != 2)
                return false;

            byte[] sal = Convert.FromBase64String(partes[0]);
            byte[] esperado = Convert.FromBase64String(partes[1]);
            byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, BytesHash);

            // Comparacion en tiempo constante
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
    }
}
