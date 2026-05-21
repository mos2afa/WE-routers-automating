using HtmlAgilityPack;
using System.Text;
using System.Text.Json;

namespace Cracking_My_Router;
public class RouterClient
{
    private static readonly string MainURL = "https://192.168.1.1/";

    private readonly RouterSession _session;

    // sections
    public DeviceManagmentSection DeviceManagment { get; private set; } = null!;
    public WlanStatisticsSection WlanStatistics { get; private set; } = null!;
    public WlanBasicSettingsSection WlanBasicSettings { get; private set; } = null!;
    public WlanFilteringDevicesSection WlanFilteringDevices { get; private set; } = null!;
    public DevicesInfoSection DevicesInfo { get; private set; } = null!;
    public SpeedRateSection SpeedRate { get; private set; } = null!;
    public LogsSection Logs { get; private set; } = null!;

    private RouterClient()
    {
        _session = new RouterSession();
    }

    public static async Task<RouterClient> EnterAsync(string username, string password)
    {
        RouterClient client = new RouterClient();

        var doc = await client.GetMainPage(MainURL);
        client._session.UpdateCSRF(doc);
        await client.LoginAsync(username, password);

        client.DeviceManagment = new DeviceManagmentSection(client._session);
        client.WlanStatistics = new WlanStatisticsSection(client._session);
        client.WlanBasicSettings = new WlanBasicSettingsSection(client._session);
        client.WlanFilteringDevices = new WlanFilteringDevicesSection(client._session);
        client.DevicesInfo = new DevicesInfoSection(client._session);
        client.SpeedRate = new SpeedRateSection(client._session);
        client.Logs = new LogsSection(client._session);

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

    private async Task LoginAsync(string username, string password)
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

        await _session.HttpClient.PostAsync(
            "https://192.168.1.1/api/system/user_login",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        string html = await _session.HttpClient.GetStringAsync("https://192.168.1.1/html/wizard/wizard.html");
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        _session.UpdateCSRF(doc);
    }
}