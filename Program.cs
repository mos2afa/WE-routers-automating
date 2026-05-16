
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "14905944");

        var devicesInfo = client.DevicesInfo;

        UpdateWlanFilterDto dto = new UpdateWlanFilterDto()
        {
            MacFilterPolicy = WlanFilter.enMacFilterPolicy.DisallowSpecific,
            MacFilters = new List<MacAddressItem>() { new MacAddressItem()
            {
                MACAddress = devicesInfo.First(d => d.ActualName == "my-phone").MACAddress,
            } }
        };

        var success = await client.UpdateMacFilterAsync("InternetGatewayDevice.LANDevice.1.WLANConfiguration.6.",dto);

        Console.WriteLine(success);
    }
}