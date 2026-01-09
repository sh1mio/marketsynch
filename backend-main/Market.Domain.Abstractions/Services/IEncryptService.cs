namespace Market.Domain.Abstractions.Services;

public interface IEncryptService
{
    string Decrypt(string cipherText);
    string Encrypt(string clearText);
}