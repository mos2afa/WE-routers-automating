using HtmlAgilityPack;
using System.Text;
using System.Text.Json;

namespace Cracking_My_Router;
public class RouterClient
{
    private static readonly string MainURL = "https://192.168.1.1/";

    private readonly RouterSession _session;

    // Sections
    public DeviceManagmentSection DeviceManagment { get; private set; }
    public WlanStatisticsSection WlanStatistics { get; private set; }
    public WlanBasicSettingsSection WlanBasicSettings { get; private set; }
    public WlanFilteringDevicesSection WlanFilteringDevices { get; private set; }
    public DevicesInfoSection DevicesInfo { get; private set; }
    public SpeedRateSection SpeedRate { get; private set; }
    public LogsSection Logs { get; private set; }
    public WLANsSection WLANs { get; private set; }

    private RouterClient()
    {
        _session = new RouterSession();

        DeviceManagment = new DeviceManagmentSection(_session);
        WlanStatistics = new WlanStatisticsSection(_session);
        WlanBasicSettings = new WlanBasicSettingsSection(_session);
        WlanFilteringDevices = new WlanFilteringDevicesSection(_session);
        DevicesInfo = new DevicesInfoSection(_session);
        SpeedRate = new SpeedRateSection(_session);
        Logs = new LogsSection(_session);

        WLANs = new WLANsSection(_session);
    }

    /// <returns>A new object having a valid session</returns>
    /// <exception cref="ArgumentException"></exception>
    public static async Task<RouterClient> EnterAsync(string username, string password)
    {
        RouterClient client = new RouterClient();

        var doc = await client.GetMainPage(MainURL);
        client._session.UpdateCSRF(doc);
        var successLogin = await client.LoginAsync(username, password);

        if (!successLogin)
            throw new ArgumentException("Username or password is invalid");

        _ = client._session.HeartbeatEvery(TimeSpan.FromSeconds(5));

        return client;
    }

    private async Task<HtmlDocument> GetMainPage(string url)
    {
        var html = await _session.HttpClient.GetStringAsync(url);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);
        return doc;
    }

    /// <returns>true if succeeded, otherwise false</returns>
    private async Task<bool> LoginAsync(string username, string password)
    {
        string finalPassword = RouterAuth.BuildPassword(username, password, _session.CSRF);

        var payload = new
        {
            csrf = _session.CSRF,
            data = new
            {
                UserName = username,
                Password = finalPassword
            }
        };

        var json = JsonSerializer.Serialize(payload);

        var response = await _session.HttpClient.PostAsync(
            "https://192.168.1.1/api/system/user_login",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        string rawResponse = await response.Content.ReadAsStringAsync();

        var jsonDocument = Helper.trimResponseToJsonDocument(rawResponse, Helper.enResponseType.Object);

        string errorCategory = jsonDocument.RootElement.GetProperty("errorCategory").GetString()!;

        string html = await _session.HttpClient.GetStringAsync("https://192.168.1.1/html/wizard/wizard.html");

        _session.UpdateCSRF(html);

        return errorCategory == "ok";
    }
}