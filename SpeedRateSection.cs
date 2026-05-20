using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Cracking_My_Router;
public class SpeedRateSection
{
    private readonly RouterSession _session;
    public SpeedRateSection(RouterSession routerSession)
    {
        _session = routerSession;
    }

    public async Task<bool> ChangeSpeedRate(float Rate)
    {
        string url = "https://192.168.1.1/api/ntwk/WlanBasic?showpass=false";
        
        var obj = new
        {
            csrf = _session.CSRF,
            action = "SendSettings",
            data = new
            {
                config2g = new
                {
                    ID = "InternetGatewayDevice.LANDevice.1.WLANConfiguration.1.",
                    country = "EG",
                    power = 100,
                    mode = "b",
                    channel = 0,
                    wmm = true,
                    rate = Rate.ToString()
                },
                config5g = new
                {
                    ID = "InternetGatewayDevice.LANDevice.1.WLANConfiguration.5.",
                    country = "EG",
                    power = 100,
                    mode = "a/n/ac",
                    channel = 0,
                    wmm = true,
                    X_BeamFormingEnable = true,
                    nmcs = "auto",
                    nbw = "20_40",
                    ngi = "long"
                }
            }
        };

        string json = JsonSerializer.Serialize(obj);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _session.HttpClient.PostAsync(url, content);

        string responseBody = await response.Content.ReadAsStringAsync();

        var operationResponse = OperationResponse.FromString(responseBody);

        _session.UpdateCSRF(operationResponse.NewCSRF);
        return operationResponse.Success;
    }
}
