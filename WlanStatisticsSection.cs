using System.Text.Json;

namespace Cracking_My_Router;
public class WlanStatisticsSection
{
    private readonly RouterSession _session;

    public WlanStatisticsSection(RouterSession session)
    {
        _session = session;
    }

    public async Task<List<WlanStatistic>> GetWifiInfoAsync()
    {
        var url = "https://192.168.1.1/api/ntwk/wifi_info";

        var response = await _session.HttpClient.GetStringAsync(url);

        string json = Helper.trimResponseToValidJsonString(response);

        var result = JsonSerializer.Deserialize<List<WlanStatistic>>(json);

        return result ?? new List<WlanStatistic>();
    }
}