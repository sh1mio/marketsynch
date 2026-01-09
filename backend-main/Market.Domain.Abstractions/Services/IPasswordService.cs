namespace Market.Domain.Abstractions.Services;

public interface IPasswordService
{
    string GenerateSalt();
    string HashSHA256Password(string password, string salt);
    bool VerifyPassword(string enteredPassword, string storedSalt, string storedHash);
}
