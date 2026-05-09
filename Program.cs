using HtmlAgilityPack;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

public partial class Program
{
    public static async Task Main()
    {
        RouterClient routerClient = new RouterClient();
        var result = await routerClient.EnterRouterAsync();

        Console.WriteLine(result.CSRF);

        await WlanSettings.ChangeSpeedRate(11, result.CSRF, result.HttpClient);
    }
}

public class CSRF
{
    public CSRF(string? csrfParam, string? csrfToken)
    {
        this.Param = csrfParam;
        this.Token = csrfToken;
    }
    public CSRF() { }

    public string? Param { get; set; }
    public string? Token { get; set; }

    public override string ToString()
    {
        return $"CSRF Param: " + Param
            + $"\nCSRF Token: " + Token;
    }
}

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

    public static string BuildPassword(string username, string password, string csrf_param, string csrf_token)
    {
        // 1. SHA256(password) → HEX
        string passHex = SHA256Hex(password);

        // 2. Base64 للـ HEX STRING (مش bytes)
        string passBase64 = ToBase64(Encoding.UTF8.GetBytes(passHex));

        // 3. تركيب b
        string b = username + passBase64 + csrf_param + csrf_token;

        // 4. SHA256 النهائي
        return SHA256Hex(b);
    }
}

public static class WlanSettings
{

    

    private static string? GetSelectedOption(string html, string id)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        return doc.GetElementbyId(id)?
            .SelectSingleNode(".//option[@selected]")?
            .InnerText
            .Trim();
    }

    public static List<string> GetOptions(string html, string id)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);
    
        return doc.GetElementbyId(id)?
            .SelectNodes(".//option")?
            .Select(o => o.InnerText.Trim())
            .ToList()
            ?? new List<string>();
    }

    public static async Task ChangeSpeedRate(float Rate,CSRF csrf,HttpClient httpClient)
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=false";

        var obj = new
        {
            csrf = new
            {
                csrf_param = csrf.Param,
                csrf_token = csrf.Token
            },
            action = "SendSettings",
            data = new
            {
                config2g = new
                {
                    ID = "InternetGatewayDevice.LANDevice.1.WLANConfiguration.1.",
                    country = "EG",
                    power = 100,
                    mode = "b",
                    channel = 0,
                    wmm = true,
                    rate = Rate.ToString()
                },
                config5g = new
                {
                    ID = "InternetGatewayDevice.LANDevice.1.WLANConfiguration.5.",
                    country = "EG",
                    power = 100,
                    mode = "a/n/ac",
                    channel = 0,
                    wmm = true,
                    X_BeamFormingEnable = true,
                    nmcs = "auto",
                    nbw = "20_40",
                    ngi = "long"
                }
            }
        };

        string json = JsonSerializer.Serialize(obj);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync(url, content);

        string responseBody = await response.Content.ReadAsStringAsync();

        Console.WriteLine(responseBody);
    }
}
public class RouterRequestResult
{
    public RouterRequestResult(HttpClient httpClient, CSRF cSRF)
    {
        HttpClient = httpClient;
        CSRF = cSRF;
    }

    public HttpClient HttpClient { get; set; } = null!;
    public CSRF CSRF { get; set; } = new CSRF();
    public string? Html { get; set; }


}
public class RouterRequestResult<T> :RouterRequestResult
{
    public T? Result { get; set; }
    public RouterRequestResult(HttpClient httpClient, CSRF cSRF) : base(httpClient, cSRF)
    {

    }
}


public class RouterClient
{
    private static readonly string MainURL = "https://192.168.1.1/";

    public HttpClient HttpClient { get; set; } = null!;
    public CSRF CSRF { get; set; } = new CSRF();

    public async Task<RouterRequestResult> EnterRouterAsync()
    {
        RouterClient routerClient = new RouterClient();
        var InitResult = await InitAsync(MainURL);

        var LoginResult = await LoginAsync("admin", "14905944", InitResult.CSRF, InitResult.HttpClient);
        return new RouterRequestResult(LoginResult.HttpClient, LoginResult.CSRF);
    }

    private HttpClient getCustomHttpClient(CookieContainer cookies)
    {
        var handler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = cookies,
            ServerCertificateCustomValidationCallback =
        (req, cert, chain, errors) => true
        };
        return new HttpClient(handler);
    }

    private void UpdateCSRF(CSRF csrf)
    {
        this.CSRF = csrf;
    }

    private static async Task<RouterRequestResult> InitAsync(string url)
    {
        var _cookies = new CookieContainer();

        var handler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = _cookies,
            ServerCertificateCustomValidationCallback =
                (req, cert, chain, errors) => true
        };

        var client = new HttpClient(handler);

        var html = await client.GetStringAsync(url);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var csrfParamNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_param']");
        var csrfTokenNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_token']");

        string? CSRFParam = csrfParamNode?.GetAttributeValue("content", "");
        string? CSRFToken = csrfTokenNode?.GetAttributeValue("content", "");
        CSRF csrf = new CSRF(CSRFParam,CSRFToken);
        var result = new RouterRequestResult(client, csrf);
        result.Html = html;

        return result;
    }

    private static async Task<RouterRequestResult> LoginAsync(
    string username,
    string password,
    CSRF csrf,
    HttpClient client)
    {
        string finalPassword = RouterAuth.BuildPassword(username, password, csrf.Param!, csrf.Token!);

        var payload = new
        {
            csrf = new
            {
                csrf_param = csrf.Param,
                csrf_token = csrf.Token
            },
            data = new
            {
                UserName = username,
                Password = finalPassword
            }
        };

        var json = JsonSerializer.Serialize(payload);

        await client.PostAsync(
            "https://192.168.1.1/api/system/user_login",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        string html = await client.GetStringAsync("https://192.168.1.1/html/wizard/wizard.html");
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var csrfParamNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_param']");
        var csrfTokenNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_token']");

        CSRF newCsrf = new CSRF();
        newCsrf.Param = csrfParamNode?.GetAttributeValue("content", "");
        newCsrf.Token = csrfTokenNode?.GetAttributeValue("content", "");

        return new RouterRequestResult(client,newCsrf);
    }
}