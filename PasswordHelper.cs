using System.Security.Cryptography;

namespace Souvlaki;

public static class PasswordHelper
{
    public static string CreateSalt()
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(salt);
    }

    public static string Hash(string password, string salt)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes,
            600000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }

    public static bool Matches(string password, string salt, string savedHash)
    {
        byte[] hash = Convert.FromBase64String(Hash(password, salt));
        byte[] expected = Convert.FromBase64String(savedHash);
        return CryptographicOperations.FixedTimeEquals(hash, expected);
    }
}
