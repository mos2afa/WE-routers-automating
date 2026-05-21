
using System.Text.Json;

namespace Cracking_My_Router
{
    public class LogsSection
    {
        private readonly RouterSession _session;
        public LogsSection(RouterSession routerSession)
        {
            _session = routerSession;
        }
        public async Task<List<Log>> GetLogs()
        {
            string endpoint = "https://192.168.1.1/api/system/loginfo";
            string rawResponse = await _session.HttpClient.GetStringAsync(endpoint);
            string jsonString = Helper.trimResponseToValidJsonString(rawResponse,Helper.enResponseType.Object);
            JsonDocument doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;

            string logsString = root.GetProperty("LogContent").GetString()!;

            var logLines = logsString.Split('\n');

            var logs = new List<Log>();
            foreach (var logLine in logLines)
            {
                var logStr = logLine.Split("|");
                try
                {
                    var log = new Log(DateTime.Parse(logStr[0]), logStr[1], logStr[2], logStr[3]);
                    logs.Add(log);
                }catch { }
            }
            return logs;
        }
    }
}
public class Log
{
    public Log(DateTime date, string type, string level, string content)
    {
        Date = date;
        Type = type;
        Level = level;
        Content = content;
    }

    public DateTime Date { get; set; }
    public string Type { get; set; }
    public string Level { get; set; }
    public string Content { get; set; }
}
public static class LogsExtension
{
    public static void PrintAll(this IEnumerable<Log> logs)
    {
        Console.WriteLine($"====================== {logs.Count():000} logs ========================");
        foreach (var l in logs)
        {
            string s =
$@" --------------------------------------------------------
 | Date    : {l.Date}
 | Type    : {l.Type}
 | Level   : {l.Level}
 | Content : {l.Content}";
            Console.WriteLine(s);
        }
        Console.WriteLine("==========================================================");
    }
}