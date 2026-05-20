using System.Text.Json.Serialization;

public class WlanStatistic
{
    [JsonPropertyName("receivebytes")]
    public long ReceiveBytes { get; set; }

    [JsonPropertyName("sendbytes")]
    public long SendBytes { get; set; }

    [JsonPropertyName("wifimode")]
    public string WifiMode { get; set; } = "";

    [JsonPropertyName("senddiscard")]
    public int SendDiscard { get; set; }

    [JsonPropertyName("senderror")]
    public int SendError { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("receivepacket")]
    public long ReceivePacket { get; set; }

    [JsonPropertyName("sendpacket")]
    public long SendPacket { get; set; }

    [JsonPropertyName("receivediscard")]
    public int ReceiveDiscard { get; set; }

    [JsonPropertyName("receiveerror")]
    public long ReceiveError { get; set; }

    public override string ToString()
    {
        return $@"Name: {Name},
        Receive: {FormatBytes(ReceiveBytes)}, Send: {FormatBytes(SendBytes)}, Total: {FormatBytes(ReceiveBytes+SendBytes)},
        WifiMode: {WifiMode}, SendDiscard: {SendDiscard}, SendError: {SendError},
        ReceivePacket: {ReceivePacket}, SendPacket: {SendPacket},
        ReceiveDiscard: {ReceiveDiscard},ReceiveError: {ReceiveError}"+"\n";
    }
    private static string FormatBytes(long bytes)
    {
        const double KB = 1024;
        const double MB = KB * 1024;
        const double GB = MB * 1024;
        
        if (bytes >= GB)
            return $"{bytes / GB:F2} GB";

        if (bytes >= MB)
            return $"{bytes / MB:F2} MB";

        if (bytes >= KB)
            return $"{bytes / KB:F2} KB";

        return $"{bytes} Bytes";
    }
}