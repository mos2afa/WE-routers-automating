using System.Text;
using System.Text.Json;

namespace Cracking_My_Router;
public class DeviceManagmentSection
{
    private readonly RouterSession _session;

    public DeviceManagmentSection(RouterSession session)
    {
        _session = session;
    }

    /// <returns>true if succeeded, otherwise false</returns>
    public async Task<bool> Reboot()
    {
        string url = "https://192.168.1.1/api/service/reboot.cgi";

        string json = JsonSerializer.Serialize(_session.CSRF);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _session.HttpClient.PostAsync(url, content);
        string rawResponse = await response.Content.ReadAsStringAsync();

        return OperationResponse.FromString(rawResponse).Success;
    }

    /// <returns>true if succeeded, otherwise false</returns>
    public async Task<bool> BackupSettings(string filePath)
    {
        try
        {
            string url = "https://192.168.1.1/api/system/downloadcfg";

            var bytes = await _session.HttpClient.GetByteArrayAsync(url);

            File.WriteAllBytes(filePath, bytes);

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <returns>true if succeeded, otherwise false</returns>
    public async Task<bool> RestoreSettingsFromFile(string filePath)
    {
        string url = "https://192.168.1.1/html/uploadconfigfile.cgi";
        var CSRF = _session.CSRF;

        string boundary = "----WebKitFormBoundaryVlsWTwhcmpV0g5f7";
        string fileName = Path.GetFileName(filePath);

        var headerBuilder = new StringBuilder();
        headerBuilder.Append($"--{boundary}\r\n");
        headerBuilder.Append("Content-Disposition: form-data; name=\"csrf_token\"\r\n\r\n");
        headerBuilder.Append($"csrf:{CSRF.Param}{CSRF.Token}\r\n");
        headerBuilder.Append($"--{boundary}\r\n");
        headerBuilder.Append($"Content-Disposition: form-data; name=\"configurefilename\"; filename=\"{fileName}\"\r\n");
        headerBuilder.Append("Content-Type: application/octet-stream\r\n\r\n");

        var footerBuilder = new StringBuilder();
        footerBuilder.Append("\r\n");
        footerBuilder.Append($"--{boundary}--\r\n");

        byte[] headerBytes = Encoding.UTF8.GetBytes(headerBuilder.ToString());
        byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
        byte[] footerBytes = Encoding.UTF8.GetBytes(footerBuilder.ToString());

        byte[] fullPayload = new byte[headerBytes.Length + fileBytes.Length + footerBytes.Length];
        System.Buffer.BlockCopy(headerBytes, 0, fullPayload, 0, headerBytes.Length);
        System.Buffer.BlockCopy(fileBytes, 0, fullPayload, headerBytes.Length, fileBytes.Length);
        System.Buffer.BlockCopy(footerBytes, 0, fullPayload, headerBytes.Length + fileBytes.Length, footerBytes.Length);

        using var content = new ByteArrayContent(fullPayload);
        content.Headers.Clear();
        content.Headers.TryAddWithoutValidation("Content-Type", $"multipart/form-data; boundary={boundary}");

        var response = await _session.HttpClient.PostAsync(url, content);
        string rawResponse = await response.Content.ReadAsStringAsync();

        return OperationResponse.FromString(rawResponse).Success;
    }

    /// <returns>true if succeeded, otherwise false</returns>
    public async Task<bool> RestoreDefaults()
    {
        string url = "https://192.168.1.1/api/service/restoredefcfg.cgi";

        string json = JsonSerializer.Serialize(_session.CSRF);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _session.HttpClient.PostAsync(url, content);
        string rawResponse = await response.Content.ReadAsStringAsync();

        return OperationResponse.FromString(rawResponse).Success;
    }
}