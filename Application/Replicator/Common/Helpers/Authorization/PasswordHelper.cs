using System.Security.Cryptography;
using System.Text;

namespace Replicator.Common.Helpers.Authorization;

public class PasswordHelper
{
    public static string HashPassword(string password)
    {
        using var sha512 = SHA512.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha512.ComputeHash(bytes);
        var result = new StringBuilder();
        foreach (var b in hash)
            result.Append(b.ToString("x2"));
        return result.ToString();
    }
}