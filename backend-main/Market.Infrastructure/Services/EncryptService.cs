using Market.Domain.Abstractions.Services;
using System.Security.Cryptography;
using System.Text;

namespace Market.Infrastructure.Services;

public class EncryptService : IEncryptService
{

	public string Encrypt(string clearText)
	{
		string EncryptionKey = "abc123";
		byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
		using Aes encryptor = Aes.Create();

		Rfc2898DeriveBytes pdb = new(EncryptionKey, "Kirill Stratsev"u8.ToArray());
		encryptor.Key = pdb.GetBytes(32);
		encryptor.IV = pdb.GetBytes(16);
		using MemoryStream ms = new();
		using (CryptoStream cs = new(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
		{
			cs.Write(clearBytes, 0, clearBytes.Length);
			cs.Close();
		}
		clearText = Convert.ToBase64String(ms.ToArray()).Replace("/", ".");

		return clearText;
	}
	public string Decrypt(string cipherText)
	{
		string EncryptionKey = "abc123";
		cipherText = cipherText.Replace(" ", "+");
		cipherText = cipherText.Replace(".", "/");
		byte[] cipherBytes = Convert.FromBase64String(cipherText);
		using Aes encryptor = Aes.Create();

		Rfc2898DeriveBytes pdb = new(EncryptionKey, "Kirill Stratsev"u8.ToArray());
		encryptor.Key = pdb.GetBytes(32);
		encryptor.IV = pdb.GetBytes(16);
		using MemoryStream ms = new();
		using (CryptoStream cs = new(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
		{
			cs.Write(cipherBytes, 0, cipherBytes.Length);
			cs.Close();
		}
		cipherText = Encoding.Unicode.GetString(ms.ToArray());

		return cipherText;
	}
}