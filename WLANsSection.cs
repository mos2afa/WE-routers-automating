using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cracking_My_Router;
public class WLANsSection
{
    private readonly RouterSession _session;
    public WLANsSection(RouterSession routerSession)
    {
        _session = routerSession;
        Primary = new PrimaryWlans(routerSession);
        Secondary = new SecondaryWlans(routerSession);
    }

    public static async Task<List<DeviceInfo>> GetDevicesByWlanId(RouterSession routerSession,string wlanId)
    {
        var devices = await DevicesInfoSection.GetAll(routerSession);
        return devices.Where(d => d.Domain == wlanId[..^1]).ToList();
    }

    public PrimaryWlans Primary { get; }
    public SecondaryWlans Secondary { get; }
}
public class PrimaryWlans
{
    public PrimaryWlans(RouterSession routerSession)
    {
        _session = routerSession;
    }

    private readonly RouterSession _session;

    public Primary2_4GHz Primary2_4GHz { get; private set; } = null!;
    public Primary5GHz Primary5GHz { get; private set; } = null!;

    public async Task InitAsync()
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=true";

        var response = await _session.HttpClient.GetStringAsync(url);
        string json = Helper.trimResponseToValidJsonString(response, Helper.enResponseType.Array);

        var wlanInfos = JsonSerializer.Deserialize<List<PrimaryWLanInfo>>(json)!;

        Primary2_4GHz = new Primary2_4GHz(_session, wlanInfos[0]);
        Primary5GHz = new Primary5GHz(_session, wlanInfos[1]);
    }
}
public class SecondaryWlans
{
    public SecondaryWlans(RouterSession routerSession)
    {
        _session = routerSession;
    }

    private readonly RouterSession _session;

    public Secondary2_4GHz Secondary2_4GHz { get; private set; } = null!;
    public Secondary5GHz Secondary5GHz { get; private set; } = null!;

    public async Task InitAsync()
    {
        string url = "https://192.168.1.1/api/ntwk/wlan_ssids?showpass=true";

        var response = await _session.HttpClient.GetStringAsync(url);
        string json = Helper.trimResponseToValidJsonString(response, Helper.enResponseType.Array);

        var wlanInfos = JsonSerializer.Deserialize<List<SecondaryWLanInfo>>(json)!;

        Secondary2_4GHz = new Secondary2_4GHz(_session, wlanInfos[0]);
        Secondary5GHz = new Secondary5GHz(_session, wlanInfos[1]);
    }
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
    public Primary2_4GHz(RouterSession routerSession, PrimaryWLanInfo primaryWLanInfo)
    {
        _session = routerSession;
        Info = primaryWLanInfo;
    }

    public PrimaryWLanInfo Info { get; }

    public async Task<List<DeviceInfo>> GetDevices()
    => await WLANsSection.GetDevicesByWlanId(_session,Info.Id);
}
public class Primary5GHz
{
    private readonly RouterSession _session;
    public Primary5GHz(RouterSession routerSession, PrimaryWLanInfo primaryWLanInfo)
    {
        _session = routerSession;
        Info = primaryWLanInfo;
    }
    public PrimaryWLanInfo Info { get; }
    public async Task<List<DeviceInfo>> GetDevices()
    => await WLANsSection.GetDevicesByWlanId(_session, Info.Id);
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
    public Secondary2_4GHz(RouterSession routerSession, SecondaryWLanInfo secondaryWLanInfo)
    {
        _session = routerSession;
        Info = secondaryWLanInfo;
    }

    public SecondaryWLanInfo Info { get; }
    public async Task<List<DeviceInfo>> GetDevices()
    => await WLANsSection.GetDevicesByWlanId(_session, Info.Id);
}
public class Secondary5GHz
{
    private readonly RouterSession _session;
    public Secondary5GHz(RouterSession routerSession, SecondaryWLanInfo secondaryWLanInfo)
    {
        _session = routerSession;
        Info = secondaryWLanInfo;
    }

    public SecondaryWLanInfo Info { get; }
    public async Task<List<DeviceInfo>> GetDevices()
    => await WLANsSection.GetDevicesByWlanId(_session, Info.Id);
}