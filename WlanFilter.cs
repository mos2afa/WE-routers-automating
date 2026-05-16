using static Cracking_My_Router.WlanFilter;

namespace Cracking_My_Router;

#pragma warning disable

public class MacAddressItem
{
    public string MACAddress { get; set; }
}


public class WlanFilter
{
    public enum enMacFilterPolicy
    {
        DisallowSpecific = 0,
        AllowSpecific = 1,
        AllowAll = 2
    }

    public string FrequencyBand { get; set; }
    public string Name { get; set; }
    public bool MACAddressControlEnabled => MacFilterPolicy != enMacFilterPolicy.AllowAll;
    public string ID { get; set; }
    public List<MacAddressItem> MACAddresses { get; set; }
    public string SSID { get; set; }
    public enMacFilterPolicy MacFilterPolicy { get; set; }

    public override string ToString()
    {
        var macs = (MACAddresses!=null && MACAddresses.Any() )
            ? string.Join(", ", MACAddresses.Select(m => m.MACAddress))
            : "No MAC Addresses";

        return
$@"SSID               : {SSID}
Name               : {Name}
Frequency Band     : {FrequencyBand}
MAC Control Enabled: {MACAddressControlEnabled}
Filter Policy      : {MacFilterPolicy}
ID                 : {ID}
MAC Addresses      : {macs}" + "\n";
    }
}

public class UpdateWlanFilterDto
{
    public bool MACAddressControlEnabled => MacFilterPolicy != enMacFilterPolicy.AllowAll;
    public enMacFilterPolicy MacFilterPolicy { get; set; }
    public List<MacAddressItem> MacFilters { get; set; }
}