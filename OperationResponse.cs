using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cracking_My_Router;

public class OperationResponse
{
    public CSRF NewCSRF { get; set; } = new CSRF();
    public bool Success { get; set; }

    public static OperationResponse FromString(string responseString)
    {
        var match = Regex.Match(responseString, @"\{.*\}");

        if (!match.Success)
            throw new ArgumentException("response string is invalid");

        string json = match.Value;

        using JsonDocument doc = JsonDocument.Parse(json);

        var root = doc.RootElement;

        var param = root.GetProperty("csrf_param").GetString();
        var token = root.GetProperty("csrf_token").GetString();

        return new OperationResponse
        {
            NewCSRF = new CSRF(param, token),
            Success = root.GetProperty("errcode").GetInt32() == 0
        };
    }
}