using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Interview.Infrastructure.Security;

public interface ISecretCrypto
{
    string Encrypt(string plaintext);
    string Decrypt(string ciphertext);
}

public class SecretCrypto : ISecretCrypto
{
    private readonly byte[] _key; // 32 bytes

    public SecretCrypto(IConfiguration config)
    {
        var keyB64 = config["Security:EncryptionKeyB64"];
        if (string.IsNullOrWhiteSpace(keyB64))
            throw new InvalidOperationException("Missing Security:EncryptionKeyB64 (base64 32 bytes).");
        _key = Convert.FromBase64String(keyB64);
        if (_key.Length != 32) throw new InvalidOperationException("Encryption key must be 32 bytes.");
    }

    public string Encrypt(string plaintext)
    {
        using var aes = new AesGcm(_key);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var pt = Encoding.UTF8.GetBytes(plaintext);
        var ct = new byte[pt.Length];
        var tag = new byte[16];
        aes.Encrypt(nonce, pt, ct, tag);
        var payload = new byte[nonce.Length + ct.Length + tag.Length];
        Buffer.BlockCopy(nonce, 0, payload, 0, nonce.Length);
        Buffer.BlockCopy(ct, 0, payload, nonce.Length, ct.Length);
        Buffer.BlockCopy(tag, 0, payload, nonce.Length + ct.Length, tag.Length);
        return Convert.ToBase64String(payload);
    }

    public string Decrypt(string ciphertext)
    {
        var payload = Convert.FromBase64String(ciphertext);
        var nonce = new byte[12];
        var tag = new byte[16];
        var ct = new byte[payload.Length - nonce.Length - tag.Length];
        Buffer.BlockCopy(payload, 0, nonce, 0, nonce.Length);
        Buffer.BlockCopy(payload, nonce.Length, ct, 0, ct.Length);
        Buffer.BlockCopy(payload, nonce.Length + ct.Length, tag, 0, tag.Length);
        using var aes = new AesGcm(_key);
        var pt = new byte[ct.Length];
        aes.Decrypt(nonce, ct, tag, pt);
        return Encoding.UTF8.GetString(pt);
    }
}
