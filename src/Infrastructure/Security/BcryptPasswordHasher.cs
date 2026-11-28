using Application.Interfaces;

namespace Infrastructure.Security;

public class BcryptPasswordHasher : IPasswordHasher
{
    // BCrypt work factor: higher is slower to brute-force. 12 is a sensible default.
    private const int WorkFactor = 12;

    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string hash)
    {
        // Seed rows hold a placeholder, not a real BCrypt hash. Anything that isn't a BCrypt hash counts as no match.
        if (string.IsNullOrEmpty(hash) || !hash.StartsWith("$2"))
            return false;

        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
