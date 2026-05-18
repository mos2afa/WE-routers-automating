
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "14905944");

        var devicesInfo = client.DevicesInfo;

        devicesInfo.Where(i=>i.isActive()).PrintAll();
    }
}