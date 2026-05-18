using System.Text.Json.Serialization;

#pragma warning disable

public class Ipv6AddressInfo
{
    [JsonPropertyName("Ipv6Addr")]
    public string Ipv6Addr { get; set; }
}

public class DeviceInfo
{
    [JsonPropertyName("Active")]
    public bool Active { get; set; }

    [JsonPropertyName("Rssi")]
    public string Rssi { get; set; }

    [JsonPropertyName("HostName")]
    public string HostName { get; set; }

    [JsonPropertyName("IPv6Address")]
    public string IPv6Address { get; set; }

    [JsonPropertyName("ParentControl")]
    public bool ParentControl { get; set; }

    [JsonPropertyName("LeaseTime")]
    public string LeaseTime { get; set; }

    [JsonPropertyName("ID")]
    public string ID { get; set; }

    [JsonPropertyName("Ipv6Addrs")]
    public List<Ipv6AddressInfo> Ipv6Addrs { get; set; }

    [JsonPropertyName("AssociatedDeviceRate")]
    public string AssociatedDeviceRate { get; set; }

    [JsonPropertyName("Layer2Interface")]
    public string Layer2Interface { get; set; }

    [JsonPropertyName("ActualName")]
    public string ActualName { get; set; }

    [JsonPropertyName("WlanActive")]
    public bool WlanActive { get; set; }

    [JsonPropertyName("IPAddress")]
    public string IPAddress { get; set; }

    [JsonPropertyName("domain")]
    public string Domain { get; set; }

    [JsonPropertyName("ParentControlEnable")]
    public bool ParentControlEnable { get; set; }

    [JsonPropertyName("MACAddress")]
    public string MACAddress { get; set; }

    [JsonPropertyName("MacFilterID")]
    public string MacFilterID { get; set; }

    [JsonPropertyName("X_PhyType")]
    public string X_PhyType { get; set; }

    [JsonPropertyName("AddressSource")]
    public string AddressSource { get; set; }

    [JsonPropertyName("Active46")]
    public bool Active46 { get; set; }

    [JsonPropertyName("V6Active")]
    public bool V6Active { get; set; }

    [JsonPropertyName("IconType")]
    public string IconType { get; set; }

    [JsonPropertyName("VendorClassID")]
    public string VendorClassID { get; set; }

    public bool isActive()
    {
        return Active || Active46 || V6Active || WlanActive;
    }

    public override string ToString()
    {
        return $@"HostName: {HostName}, IPAddress: {IPAddress}, MACAddress: {MACAddress}, Active: {Active},
                Rssi: {Rssi}, LeaseTime: {LeaseTime}, ParentControl: {ParentControl},
                AssociatedDeviceRate: {AssociatedDeviceRate},Layer2Interface: {Layer2Interface},
                ActualName: {ActualName}, WlanActive: {WlanActive},
                domain: {Domain},
                ParentControlEnable: {ParentControlEnable}, MacFilterID: {MacFilterID},
                X_PhyType: {X_PhyType}, AddressSource: {AddressSource},
                Active46: {Active46}, V6Active: {V6Active}, IconType: {IconType},
                VendorClassID: {VendorClassID}" + "\n";
    }
}
public static class DeviceInfoExtensions
{
    public static void PrintAll(this IEnumerable<DeviceInfo> devicesInfo)
    {
        Console.WriteLine($"====================== {devicesInfo.Count():00} devices ========================");
        foreach (var i in devicesInfo)
        {
            string s = 
$@" --------------------------------------------------------
 | Host Name   : {i.HostName}
 | IP Address  : {i.IPAddress}
 | MAC Address : {i.MACAddress}
 | Actual Name : {i.ActualName}
 | Active      : {i.isActive()}";
            Console.WriteLine(s);
        }
        Console.WriteLine("==========================================================");
    } 
}