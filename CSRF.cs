using System.Text.Json.Serialization;

namespace Cracking_My_Router;
public class CSRF
{
    public CSRF(string? csrfParam, string? csrfToken)
    {
        this.Param = csrfParam;
        this.Token = csrfToken;
    }
    public CSRF() { }

    [JsonPropertyName("csrf_param")]
    public string? Param { get; set; }

    [JsonPropertyName("csrf_token")]
    public string? Token { get; set; }

    public override string ToString()
    {
        return $"CSRF Param: " + Param
            + $"\nCSRF Token: " + Token;
    }
}