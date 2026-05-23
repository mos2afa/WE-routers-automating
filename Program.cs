
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "router.open()");

        var Primary2_4GHz = await client.WLANs.Primary2_4GHz.GetInfo();
        Console.WriteLine(Primary2_4GHz);
        Console.WriteLine();

        var Primary5GHz = await client.WLANs.Primary5GHz.GetInfo();
        Console.WriteLine(Primary5GHz);
        Console.WriteLine();


        var Secondary2_4GHz = await client.WLANs.Secondary2_4GHz.GetInfo();
        Console.WriteLine(Secondary2_4GHz);
        Console.WriteLine();

        var Secondary5GHz = await client.WLANs.Secondary5GHz.GetInfo();
        Console.WriteLine(Secondary5GHz);
        Console.WriteLine();
    }
}