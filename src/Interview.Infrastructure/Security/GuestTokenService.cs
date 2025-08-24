using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Interview.Infrastructure.Security;

public class GuestLinkOptions { public string IssuerKey { get; set; } = "dev-key-change"; public int ExpiryMinutes { get; set; } = 180; }

public interface IGuestTokenService
{
    string CreateToken(Guid interviewId, string email);
    bool TryValidate(string token, out Guid interviewId, out string email);
}

public class GuestTokenService : IGuestTokenService
{
    private readonly GuestLinkOptions _opt;
    public GuestTokenService(IOptions<GuestLinkOptions> opt) => _opt = opt.Value;

    public string CreateToken(Guid interviewId, string email)
    {
        var exp = DateTimeOffset.UtcNow.AddMinutes(_opt.ExpiryMinutes).ToUnixTimeSeconds();
        var payload = $"{interviewId:n}|{email}|{exp}";
        var sig = Sign(payload, _opt.IssuerKey);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{payload}|{sig}"));
    }

    public bool TryValidate(string token, out Guid interviewId, out string email)
    {
        interviewId = Guid.Empty; email = "";
        try
        {
            var data = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var parts = data.Split('|');
            if (parts.Length != 4) return false;
            if (!Guid.TryParse(parts[0], out interviewId)) return false;
            email = parts[1];
            var exp = long.Parse(parts[2]);
            var sig = parts[3];
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > exp) return false;
            var expected = Sign($"{parts[0]}|{parts[1]}|{parts[2]}", _opt.IssuerKey);
            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(sig), Encoding.UTF8.GetBytes(expected));
        }
        catch { return false; }
    }

    private static string Sign(string data, string key)
    {
        using var h = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        return Convert.ToBase64String(h.ComputeHash(Encoding.UTF8.GetBytes(data)));
    }
}
