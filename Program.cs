
namespace Cracking_My_Router;
public partial class Program
{
    public static async Task Main()
    {
        RouterClient client = await RouterClient.EnterAsync("admin", "14905944");
        
        var logs = await client.Logs.GetAllAsync();
        logs.PrintAll();
    }
}