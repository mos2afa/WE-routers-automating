
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cracking_My_Router;
public class WLANs
{
    private readonly RouterSession _session;
    public WLANs(RouterSession routerSession)
    {
        _session = routerSession;

        Primary2_4GHz = new Primary2_4GHz(_session);
        Primary5GHz = new Primary5GHz(_session);

        Secondary2_4GHz = new Secondary2_4GHz(_session);
        Secondary5GHz = new Secondary5GHz(_session);
    }
    public Primary2_4GHz Primary2_4GHz { get;private set; }
    public Primary5GHz Primary5GHz { get;private set; }

    public Secondary2_4GHz Secondary2_4GHz { get;private set; }
    public Secondary5GHz Secondary5GHz { get;private set; }
}

public class PrimaryWLanInfo
{
    [JsonPropertyName("ID")]
    public string Id { get; set; } = "";

    [JsonPropertyName("WifiSsid")]
    public string Ssid { get; set; } = "";

    [JsonPropertyName("WpaPreSharedKey")]
    public string Password { get; set; } = "";

    public string WlanStandard { get; set; } = "";
    public string MaxBitRate { get; set; } = "";

    public override string ToString()
    {
        return $"SSID: {Ssid}\nPassword: {Password}\nId: {Id}\nWlanStandard: {WlanStandard}\nMaxBitRate: {MaxBitRate}";
    }
}

public class Primary2_4GHz
{
    private readonly RouterSession _session;
    public Primary2_4GHz(RouterSession routerSession)
    {
        _session = routerSession;
    }

    public async Task<PrimaryWLanInfo> GetInfo()
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=true";

        var response = await _session.HttpClient.GetStringAsync(url);
        string json = Helper.trimResponseToValidJsonString(response,Helper.enResponseType.Array);

        var wlanInfo = JsonSerializer.Deserialize<List<PrimaryWLanInfo>>(json)!;
        return wlanInfo[0];
    }

    public async Task<List<DeviceInfo>> GetDevices()
    {
        //main SSIDs  : https://192.168.1.1/api/ntwk/WlanBasic?showpass=false

        //other SSIDs : https://192.168.1.1/api/ntwk/wlan_ssids?showpass=false

        var devices = await DevicesInfoSection.GetAll(_session);
        return devices.Where(d => d.Domain == "").ToList();
    }
}
public class Primary5GHz
{
    private readonly RouterSession _session;
    public Primary5GHz(RouterSession routerSession)
    {
        _session = routerSession;
    }
    public async Task<PrimaryWLanInfo> GetInfo()
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=true";

        var response = await _session.HttpClient.GetStringAsync(url);
        string json = Helper.trimResponseToValidJsonString(response, Helper.enResponseType.Array);

        var wlanInfo = JsonSerializer.Deserialize<List<PrimaryWLanInfo>>(json)!;
        return wlanInfo[1];
    }
}

public class SecondaryWLanInfo
{
    [JsonPropertyName("ID")]
    public string Id { get; set; } = "";

    [JsonPropertyName("Ssid")]
    public string Ssid { get; set; } = "";

    [JsonPropertyName("WpaPreSharedKey")]
    public string Password { get; set; } = "";

    public override string ToString()
    {
        return $"SSID: {Ssid}\nPassword: {Password}\nId: {Id}";
    }
}

public class Secondary2_4GHz
{
    private readonly RouterSession _session;
    public Secondary2_4GHz(RouterSession routerSession)
    {
        _session = routerSession;
    }

    public async Task<SecondaryWLanInfo> GetInfo()
    {
        string url = "https://192.168.1.1/api/ntwk/wlan_ssids?showpass=true";

        var response = await _session.HttpClient.GetStringAsync(url);
        string json = Helper.trimResponseToValidJsonString(response, Helper.enResponseType.Array);

        var wlanInfo = JsonSerializer.Deserialize<List<SecondaryWLanInfo>>(json)!;
        return wlanInfo[0];
    }
}
public class Secondary5GHz
{
    private readonly RouterSession _session;
    public Secondary5GHz(RouterSession routerSession)
    {
        _session = routerSession;
    }

    public async Task<SecondaryWLanInfo> GetInfo()
    {
        string url = "https://192.168.1.1/api/ntwk/wlan_ssids?showpass=true";

        var response = await _session.HttpClient.GetStringAsync(url);
        string json = Helper.trimResponseToValidJsonString(response, Helper.enResponseType.Array);

        var wlanInfo = JsonSerializer.Deserialize<List<SecondaryWLanInfo>>(json)!;
        return wlanInfo[1];
    }
}