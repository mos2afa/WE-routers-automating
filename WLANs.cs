
namespace Cracking_My_Router;
public class WLANs
{
    private readonly RouterSession _session;
    public WLANs(RouterSession routerSession)
    {
        _session = routerSession;

        WLAN2_4GHz = new WLAN2_4GHz(_session);
        WLAN5GHz = new WLAN5GHz(_session);
    }
    public WLAN2_4GHz WLAN2_4GHz { get;private set; }
    public WLAN5GHz WLAN5GHz { get;private set; }
    
}

public class WLAN2_4GHz
{
    private readonly RouterSession _session;
    public WLAN2_4GHz(RouterSession routerSession)
    {
        _session = routerSession;
    }

    public async Task<List<DeviceInfo>> GetDevices()
    {
        //main SSIDs  : https://192.168.1.1/api/ntwk/WlanBasic?showpass=false

        //other SSIDs : https://192.168.1.1/api/ntwk/wlan_ssids?showpass=false

        var devices = await DevicesInfoSection.GetAll(_session);
        return devices.Where(d => d.Domain == "").ToList();
    }
}
public class WLAN5GHz
{
    private readonly RouterSession _session;
    public WLAN5GHz(RouterSession routerSession)
    {
        _session = routerSession;
    }
}