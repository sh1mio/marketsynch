using Market.Domain.Abstractions.Services;
using System.Security.Cryptography;
using System.Text;

namespace Market.Infrastructure.Services;

public class PasswordService : IPasswordService
{
    private const int SaltLength = 64;

    public string GenerateSalt()
    {
        byte[] salt = new byte[SaltLength];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);
        return Convert.ToBase64String(salt);
    }

    public string HashSHA256Password(string password, string salt)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] saltBytes = Encoding.UTF8.GetBytes(salt);
        byte[] saltedPassword = [.. saltBytes, .. passwordBytes];
        return Convert.ToBase64String(SHA256.HashData(saltedPassword));
    }

    public bool VerifyPassword(string enteredPassword, string storedSalt, string storedHash)
    {
        string enteredHash = HashSHA256Password(enteredPassword, storedSalt);
        return SlowEquals(storedHash, enteredHash);
    }

    private bool SlowEquals(string a, string b)
    {
        if (a.Length != b.Length)
            return false;

        byte[] aBytes = Encoding.UTF8.GetBytes(a);
        byte[] bBytes = Encoding.UTF8.GetBytes(b);

        int diff = 0;
        for (int i = 0; i < aBytes.Length; i++)
            diff |= aBytes[i] ^ bBytes[i];

        return diff == 0;
    }
}