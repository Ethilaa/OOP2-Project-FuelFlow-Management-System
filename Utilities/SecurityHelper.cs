using System.Security.Cryptography;
using System.Text;

namespace FuelManagementSystem.Utilities;

public static class SecurityHelper
{
    /// <summary>
    /// Computes uppercase SHA-256 hex digest matching SQL Server HASHBYTES('SHA2_256', ...).
    /// </summary>
    public static string HashPassword(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return string.Empty;
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainText));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (byte b in bytes)
        {
            sb.Append(b.ToString("X2"));
        }
        return sb.ToString();
    }
}
