
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "14905944");

        bool success = await client.BackupSettings("E:\\RouterSettings\\RouterConf.conf");
        Console.WriteLine(success);
    }
}