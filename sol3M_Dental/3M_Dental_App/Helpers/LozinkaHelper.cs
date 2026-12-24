using System.Security.Cryptography;

namespace _3M_Dental_App.Helpers
{
    /*
      Hesiranje lozinki pomocu PBKDF2 (HMAC-SHA256) sa nasumicnom solju od 16 bajtova.
      Format zapisa u bazi: "so_base64.hes_base64"

      Reference:
      - OWASP Password Storage Cheat Sheet (izbor algoritma, salt, broj iteracija):
        https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
      - Microsoft Learn, Rfc2898DeriveBytes.Pbkdf2:
        https://learn.microsoft.com/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2
      - Microsoft Learn, SYSLIB0060 (preporuka za staticku metodu Pbkdf2 i RandomNumberGenerator.GetBytes):
        https://learn.microsoft.com/dotnet/fundamentals/syslib-diagnostics/syslib0060
      - Microsoft Learn, CryptographicOperations.FixedTimeEquals (poredjenje bez curenja vremena):
        https://learn.microsoft.com/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals
     */
    public static class LozinkaHelper
    {
        private const int Iteracije = 600000;

        public static string Hesiraj(string lozinka)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(lozinka, salt, Iteracije, HashAlgorithmName.SHA256, 32);

            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }


        public static bool Proveri(string lozinka, string sacuvano)
        {
            var delovi = sacuvano.Split('.');
            if (delovi.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(delovi[0]);
            byte[] ocekivano = Convert.FromBase64String(delovi[1]);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(lozinka, salt, Iteracije, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(hash, ocekivano);
        }
    }
}