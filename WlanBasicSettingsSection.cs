using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cracking_My_Router;
public class WlanBasicSettingsSection
{
    private readonly RouterSession _session;
    public WlanBasicSettingsSection(RouterSession routerSession)
    {
        _session = routerSession;
    }

    public async Task<WlanBasicSettingsDto> GetWlanBasicSettings()
    {
        string endpoint = "https://192.168.1.1/api/ntwk/wlanradio";

        string response = await _session.HttpClient.GetStringAsync(endpoint);
        var match = Regex.Match(response, @"\{.*\}");

        if (!match.Success)
            return null!;

        string json = match.Value;

        using JsonDocument doc = JsonDocument.Parse(json);

        var root = doc.RootElement;

        bool Enable5G = root.GetProperty("Enable5G").GetBoolean();
        bool EnableBSD = root.GetProperty("EnableBSD").GetBoolean();
        bool Enable2G = root.GetProperty("Enable2G").GetBoolean();

        return new WlanBasicSettingsDto(Enable5G, EnableBSD, Enable2G);
    }

    public async Task UpdateWlanBasicSettings(WlanBasicSettingsDto wlanBasicSettings)
    {
        string endpoint = "https://192.168.1.1/api/ntwk/wlanradio";
        var payload = new
        {
            csrf = _session.CSRF,
            data = new
            {
                Enable5G = wlanBasicSettings.Enable5G,
                EnableBSD = wlanBasicSettings.EnableBSD,
                Enable2G = wlanBasicSettings.Enable2G
            }
        };

        string json = JsonSerializer.Serialize(payload);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _session.HttpClient.PostAsync(endpoint, content);
    }
}
