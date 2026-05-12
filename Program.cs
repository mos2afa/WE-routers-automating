using HtmlAgilityPack;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "14905944");

        var hostInfo = await client.GetDevicesInfoAsync();
        foreach (var item in hostInfo.Where(i => i.WlanActive || i.Active || i.Active46 || i.V6Active))
        {
            Console.WriteLine(item);
        }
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

}

public class RouterClient
{
    private static readonly string MainURL = "https://192.168.1.1/";

    private HttpClient _httpClient { get; set; } = null!;
    public CSRF CSRF { get; set; } = new CSRF();

    private RouterClient()
    {

    }

    public async Task UpdateWlanBasicSettings(WlanBasicSettings wlanBasicSettings)
    {
        string endpoint = "https://192.168.1.1/api/ntwk/wlanradio";
        var payload = new
        {
            csrf = new
            {
                csrf_param = CSRF.Param,
                csrf_token = CSRF.Token
            },
            data = new
            {
                Enable5G = wlanBasicSettings.Enable5G,
                EnableBSD = wlanBasicSettings.EnableBSD,
                Enable2G = wlanBasicSettings.Enable2G
            }
        };

        string json = JsonSerializer.Serialize(payload);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(endpoint, content);
    }

    public class WlanBasicSettings
    {
        public WlanBasicSettings(bool enable5G, bool enableBSD, bool enable2G)
        {
            Enable5G = enable5G;
            EnableBSD = enableBSD;
            Enable2G = enable2G;
        }

        public bool Enable5G { get; set; }
        public bool EnableBSD { get; set; }
        public bool Enable2G { get; set; }

        public override string ToString()
        {
            return $"Enable 5G: {Enable5G}\nEnable BSD: {EnableBSD}\nEnable 2G: {Enable2G}";
        }
    }

    public async Task<WlanBasicSettings> GetWlanBasicSettings()
    {
        string endpoint = "https://192.168.1.1/api/ntwk/wlanradio";

        string response = await _httpClient.GetStringAsync(endpoint);
        var match = Regex.Match(response, @"\{.*\}");

        if (!match.Success)
            return null!;

        string json = match.Value;

        using JsonDocument doc = JsonDocument.Parse(json);

        var root = doc.RootElement;

        bool Enable5G = root.GetProperty("Enable5G").GetBoolean();
        bool EnableBSD = root.GetProperty("EnableBSD").GetBoolean();
        bool Enable2G = root.GetProperty("Enable2G").GetBoolean();

        return new WlanBasicSettings(Enable5G, EnableBSD, Enable2G);
    }

    public static async Task<RouterClient> EnterAsync(string username,string password)
    {
        RouterClient client = new RouterClient();
        await client.EnterRouterAsync(username,password);

        _ = client.PollAsync("https://192.168.1.1/api/system/heartbeat");

        return client;
    }

    public async Task Reboot()
    {
        string endpoint = "https://192.168.1.1/api/service/reboot.cgi";

        var payload = new
        {
            csrf_param = CSRF.Param,
            csrf_token = CSRF.Token
        };

        string json = JsonSerializer.Serialize(payload);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await _httpClient.PostAsync(endpoint, content);
    }

    public async Task EnterRouterAsync(string username,string password)
    {
        await InitAsync(MainURL);

        await LoginAsync(username, password);
    }

    private async Task PollAsync(string url)
    {
        while (true)
        {
            _ = _httpClient.GetAsync(url);
    
            await Task.Delay(5000);
        }
    }

    public async Task ChangeSpeedRate(float Rate)
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=false";

        var obj = new
        {
            csrf = new
            {
                csrf_param = CSRF.Param,
                csrf_token = CSRF.Token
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

        var response = await _httpClient.PostAsync(url, content);

        string responseBody = await response.Content.ReadAsStringAsync();

        var apiResponse = ParseResponse(responseBody);

        UpdateCSRF(apiResponse.CSRF);

        Console.WriteLine("succeeded: " + apiResponse.Success);
    }

    private class ApiResponse
    {
        public CSRF CSRF { get; set; } = null!;
        public bool Success { get; set; }
    }

    private static ApiResponse ParseResponse(string response)
    {
        var match = Regex.Match(response, @"\{.*\}");

        if (!match.Success)
            return null!;

        string json = match.Value;

        using JsonDocument doc = JsonDocument.Parse(json);

        var root = doc.RootElement;

        var param = root.GetProperty("csrf_param").GetString();
        var token = root.GetProperty("csrf_token").GetString();

        return new ApiResponse
        {
            CSRF = new CSRF(param, token),
            Success = root.GetProperty("errcode").GetInt32() == 0
        };
    }

    private void UpdateCSRF(CSRF csrf)
    {
        this.CSRF = csrf;
    }

    private void UpdateCSRF(HtmlDocument doc)
    {
        var csrfParamNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_param']");
        var csrfTokenNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_token']");

        string? CSRFParam = csrfParamNode?.GetAttributeValue("content", "");
        string? CSRFToken = csrfTokenNode?.GetAttributeValue("content", "");
        CSRF csrf = new CSRF(CSRFParam, CSRFToken);
        UpdateCSRF(csrf);
    }

    private async Task InitAsync(string url)
    {
        var _cookies = new CookieContainer();

        var handler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = _cookies,
            ServerCertificateCustomValidationCallback =
                (req, cert, chain, errors) => true
        };

        _httpClient = new HttpClient(handler);

        var html = await _httpClient.GetStringAsync(url);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        UpdateCSRF(doc);
    }

    private async Task LoginAsync(string username,string password)
    {
        string finalPassword = RouterAuth.BuildPassword(username, password, CSRF.Param!, CSRF.Token!);

        var payload = new
        {
            csrf = new
            {
                csrf_param = CSRF.Param,
                csrf_token = CSRF.Token
            },
            data = new
            {
                UserName = username,
                Password = finalPassword
            }
        };

        var json = JsonSerializer.Serialize(payload);

        await _httpClient.PostAsync(
            "https://192.168.1.1/api/system/user_login",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        string html = await _httpClient.GetStringAsync("https://192.168.1.1/html/wizard/wizard.html");
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        UpdateCSRF(doc);
    }

    public async Task<List<NetworkStats>> GetWifiInfoAsync()
    {
        var url = "https://192.168.1.1/api/ntwk/wifi_info";

        var response = await _httpClient.GetStringAsync(url);

        string json = trimResponseToValidJsonString(response);

        var result = JsonSerializer.Deserialize<List<NetworkStats>>(json);

        return result ?? new List<NetworkStats>();
    }

    private string trimResponseToValidJsonString(string response)
    {
        int startIndex = response.IndexOf('[');
        int endIndex = response.LastIndexOf(']');

        if (startIndex == -1 || endIndex == -1)
            throw new Exception("Invalid API response");

        string json = response.Substring(startIndex, endIndex - startIndex + 1);
        return json;
    }

    public async Task<List<HostInfo>> GetDevicesInfoAsync()
    {
        var url = "https://192.168.1.1/api/system/HostInfo";

        var response = await _httpClient.GetStringAsync(url);

        string json = trimResponseToValidJsonString(response);

        var result = JsonSerializer.Deserialize<List<HostInfo>>(json);

        return result ?? new List<HostInfo>();
    }
}