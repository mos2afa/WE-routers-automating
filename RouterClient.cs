using HtmlAgilityPack;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cracking_My_Router;
public class RouterClient
{
    private static readonly string MainURL = "https://192.168.1.1/";

    private HttpClient _httpClient { get; set; } = null!;
    public CSRF CSRF { get; set; } = new CSRF();



    // Cached Info
    public List<WlanFilter> WlanFilters { get; set; } = null!;
    public List<DeviceInfo> DevicesInfo { get; set; } = null!;

    private RouterClient()
    {

    }

    public async Task UpdateWlanBasicSettings(WlanBasicSettings wlanBasicSettings)
    {
        string endpoint = "https://192.168.1.1/api/ntwk/wlanradio";
        var payload = new
        {
            csrf = CSRF,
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


    /// <returns>true if succeeded, otherwise false</returns>
    public async Task<bool> BackupSettings(string filePath)
    {
        try
        {
            string url = "https://192.168.1.1/api/system/downloadcfg";

            var bytes = await _httpClient.GetByteArrayAsync(url);

            File.WriteAllBytes(filePath, bytes);

            return true;
        }catch
        {
            return false;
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

    public static async Task<RouterClient> EnterAsync(string username, string password)
    {
        RouterClient client = new RouterClient();

        await client.InitAsync(MainURL);
        await client.LoginAsync(username, password);

        _ = client.PollAsync("https://192.168.1.1/api/system/heartbeat");

        client.WlanFilters = await client.GetWlanFiltersAsync();
        client.DevicesInfo = await client.GetDevicesInfoAsync();

        return client;
    }

    public async Task Reboot()
    {
        string endpoint = "https://192.168.1.1/api/service/reboot.cgi";

        string json = JsonSerializer.Serialize(CSRF);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await _httpClient.PostAsync(endpoint, content);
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
            csrf = CSRF,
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
    }

    private class ApiResponse
    {
        public CSRF CSRF { get; set; } = new CSRF();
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

    private async Task LoginAsync(string username, string password)
    {
        string finalPassword = RouterAuth.BuildPassword(username, password, CSRF);

        var payload = new
        {
            csrf = CSRF,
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

    enum enResponseType
    {
        Array,
        Object
    }

    private string trimResponseToValidJsonString(string response,enResponseType responseType = enResponseType.Array)
    {
        int startIndex = -1;
        int endIndex = -1;
        if (responseType == enResponseType.Array)
        {
            startIndex = response.IndexOf('[');
            endIndex = response.LastIndexOf(']');
        }
        else if(responseType == enResponseType.Object)
        {
            startIndex = response.IndexOf('{');
            endIndex = response.LastIndexOf('}');
        }
        

        if (startIndex == -1 || endIndex == -1)
            throw new Exception("Invalid API response");

        string json = response.Substring(startIndex, endIndex - startIndex + 1);
        return json;
    }

    public async Task<List<DeviceInfo>> GetDevicesInfoAsync()
    {
        var url = "https://192.168.1.1/api/system/HostInfo";

        var response = await _httpClient.GetStringAsync(url);

        string json = trimResponseToValidJsonString(response);

        var result = JsonSerializer.Deserialize<List<DeviceInfo>>(json);

        return result ?? new List<DeviceInfo>();
    }
    public async Task<List<WlanFilter>> GetWlanFiltersAsync()
    {
        var url = "https://192.168.1.1/api/ntwk/wlanfilterone";

        var response = await _httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = trimResponseToValidJsonString( await response.Content.ReadAsStringAsync() );

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<List<WlanFilter>>(json, options)!;
    }

    public async Task<bool> UpdateMacFilterAsync(string wlanId,
        UpdateWlanFilterDto dto)
    {
        string FrequencyBand = this.WlanFilters.First(w => w.ID == wlanId).FrequencyBand;
        var payload = new
        {
            csrf = CSRF,
            data = new
            {
                ID = wlanId,
                FrequencyBand = FrequencyBand,
                MACAddressControlEnabled = dto.MACAddressControlEnabled,
                MacFilterPolicy = dto.MacFilterPolicy,

                MacFilters = dto.MacFilters
            }
        };

        

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = null
        };

        var json = JsonSerializer.Serialize(payload, options);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            "https://192.168.1.1/api/ntwk/wlanfilterone",
            content);

        var responseJson = await response.Content.ReadAsStringAsync();
        responseJson = trimResponseToValidJsonString(responseJson,enResponseType.Object);

        response.EnsureSuccessStatusCode();

        var apiResponse = ParseResponse(responseJson);

        UpdateCSRF(apiResponse!.CSRF);

        return apiResponse.Success;
    }
}