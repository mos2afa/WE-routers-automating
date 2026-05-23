
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "router.open()");

        var logs = await client.SpeedRate.GetSpeedRate();
        Console.WriteLine(logs);
    }
}