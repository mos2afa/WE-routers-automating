using HtmlAgilityPack;
using System.Diagnostics.Metrics;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

public partial class Program
{
    public static string MainURL = "https://192.168.1.1/";
    public static async Task Main()
    {
        RouterClient routerClient = new RouterClient();
        var result = await routerClient.InitAsync(MainURL);

        var csrf1 = new CSRF(result.CsrfParam, result.CsrfToken);

        Console.WriteLine(result);

        HttpClient httpClient = getCustomHttpClient(result.Cookies);

        var csrf2 = await RouterClient.LoginAsync("admin", "14905944", csrf1, httpClient);

        await WlanSettings.ChangeSpeedRate(11, csrf2, httpClient);
    }
    public static HttpClient getCustomHttpClient(CookieContainer cookies)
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
}

public class CSRF
{
    public CSRF(string? csrfParam, string? csrfToken)
    {
        this.csrfParam = csrfParam;
        this.csrfToken = csrfToken;
    }
    public CSRF() { }

    public string? csrfParam { get; set; }
    public string? csrfToken { get; set; }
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
    public static async Task ChangeSpeedRate(int Rate,CSRF csrf,HttpClient httpClient)
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=false";

        var obj = new
        {
            csrf = new
            {
                csrf_param = csrf.csrfParam,
                csrf_token = csrf.csrfToken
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

public class RouterSession
{
    public CookieContainer Cookies { get; private set; } = new CookieContainer();
    private HttpClient client;

    public RouterSession()
    {
        var handler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = Cookies,
            ServerCertificateCustomValidationCallback =
                (req, cert, chain, errors) => true
        };

        client = new HttpClient(handler);
    }

    public async Task<string> InitAsync()
    {
        var html = await client.GetStringAsync("https://192.168.1.1");

        return html;
    }

    public void PrintCookies()
    {
        var uri = new Uri("https://192.168.1.1/");

        var cookieList = Cookies.GetCookies(uri);

        foreach (Cookie c in cookieList)
        {
            Console.WriteLine($"{c.Name} = {c.Value}");
        }
    }
}

public class RouterInitResult
{
    public string? CsrfParam { get; set; }
    public string? CsrfToken { get; set; }
    public CookieContainer Cookies { get; set; } = new CookieContainer();
    public string? Html { get; set; }

    public string GetCookieHeader()
    {
        var cookie = Cookies.GetAllCookies()[0];
        string cookieHeader = $"{cookie.Name}={cookie.Value}";
        return cookieHeader;
    }

    public override string ToString()
    {
        return $"CsrfParam:{CsrfParam}\n"
            + $"CsrfToken:{CsrfToken}\n"
            + $"{GetCookieHeader()}";
    }
}

public class RouterClient
{
    public async Task<RouterInitResult> InitAsync(string url)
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

        var result = new RouterInitResult();

        var html = await client.GetStringAsync(url);
        result.Html = html;

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var csrfParamNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_param']");
        var csrfTokenNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_token']");

        result.CsrfParam = csrfParamNode?.GetAttributeValue("content", "");
        result.CsrfToken = csrfTokenNode?.GetAttributeValue("content", "");

        result.Cookies = _cookies;

        return result;
    }

    public static async Task<CSRF> LoginAsync(
    string username,
    string password,
    CSRF csrf,
    HttpClient client)
    {
        string finalPassword = RouterAuth.BuildPassword(username, password, csrf.csrfParam!, csrf.csrfToken!);

        var payload = new
        {
            csrf = new
            {
                csrf_param = csrf.csrfParam,
                csrf_token = csrf.csrfToken
            },
            data = new
            {
                UserName = username,
                Password = finalPassword
            }
        };

        var json = JsonSerializer.Serialize(payload);

        var response = await client.PostAsync(
            "https://192.168.1.1/api/system/user_login",
            new StringContent(json, Encoding.UTF8, "application/json")
        );



        //we should here return the new csrf
        string s = await response.Content.ReadAsStringAsync();
        var doc = new HtmlDocument();
        doc.LoadHtml(s);

        var csrfParamNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_param']");
        var csrfTokenNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_token']");

        CSRF newCsrf = new CSRF();

        newCsrf.csrfParam = csrfParamNode?.GetAttributeValue("content", "");
        newCsrf.csrfToken = csrfTokenNode?.GetAttributeValue("content", "");

        Console.WriteLine(newCsrf.csrfParam);
        Console.WriteLine(newCsrf.csrfToken);

        return newCsrf;
    }
}