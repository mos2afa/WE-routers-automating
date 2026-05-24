
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "router.open()");

        await client.WLANs.Primary.InitAsync();
        await client.WLANs.Secondary.InitAsync();


        Console.WriteLine("Primary 2.4GHz");
        var devicesPrimary2_4 = await client.WLANs.Primary.Primary2_4GHz.GetDevices();
        devicesPrimary2_4.Where(d => d.isActive()).PrintAll();

        Console.WriteLine("\n\nSecondary 5GHz");
        var devicesPrimary5 = await client.WLANs.Primary.Primary5GHz.GetDevices();
        devicesPrimary5.Where(d => d.isActive()).PrintAll();

        
        Console.WriteLine("\n\nSecondary 2.4GHz");
        var devicesSecondary2_4 = await client.WLANs.Secondary.Secondary2_4GHz.GetDevices();
        devicesSecondary2_4.Where(d => d.isActive()).PrintAll();

        Console.WriteLine("\n\nSecondary 5GHz");
        var devicesSecondary5 = await client.WLANs.Secondary.Secondary5GHz.GetDevices();
        devicesSecondary5.Where(d => d.isActive()).PrintAll();
    }
}