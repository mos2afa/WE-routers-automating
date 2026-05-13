using System.Security.Cryptography;
using System.Text;

namespace Cracking_My_Router;
public static class RouterAuth
{
    public static byte[] SHA256Bytes(string input)
    {
        using (SHA256 sha = SHA256.Create())
        {
            return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }

    public static string SHA256Hex(string input)
    {
        byte[] hash = SHA256Bytes(input);

        StringBuilder sb = new StringBuilder();
        foreach (byte b in hash)
            sb.Append(b.ToString("x2"));

        return sb.ToString();
    }

    public static string ToBase64(byte[] data)
    {
        return Convert.ToBase64String(data);
    }

    public static string BuildPassword(string username, string password, CSRF CSRF)
    {
        string passHex = SHA256Hex(password);

        string passBase64 = ToBase64(Encoding.UTF8.GetBytes(passHex));

        string b = username + passBase64 + CSRF.Param + CSRF.Token;

        return SHA256Hex(b);
    }
}