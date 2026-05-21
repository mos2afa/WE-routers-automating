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
        public async Task<List<Log>> GetAllAsync()
        {
            string endpoint = "https://192.168.1.1/api/system/loginfo";

            string rawResponse = await _session.HttpClient.GetStringAsync(endpoint);
            string jsonString = Helper.trimResponseToValidJsonString(rawResponse,Helper.enResponseType.Object);
            var root = JsonDocument.Parse(jsonString).RootElement;

            string logsString = root.GetProperty("LogContent").GetString()!;

            var logLines = logsString.Split('\n',StringSplitOptions.RemoveEmptyEntries);
            var logs = new List<Log>();
            foreach (var line in logLines)
            {
                logs.Add(Log.FromLineString(line));
            }
            return logs;
        }
    }
}
public class Log
{
    public DateTime Date { get; set; }
    public string Type { get; set; }
    public string Level { get; set; }
    public string Content { get; set; }
    public Log(DateTime date, string type, string level, string content)
    {
        Date = date;
        Type = type;
        Level = level;
        Content = content;
    }

    public static Log FromLineString(string line)
    {
        var logStr = line.Split('|');

        return new Log(DateTime.Parse(logStr[0]), logStr[1], logStr[2], logStr[3]);
    }
}
public static class LogsExtension
{
    public static void PrintAll(this IEnumerable<Log> logs)
    {
        Console.WriteLine($"================+====== {logs.Count():000} logs =======+=================");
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
        Console.WriteLine("=============================+============================");
    }
}