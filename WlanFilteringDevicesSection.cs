using System.Text;
using System.Text.Json;
using static Cracking_My_Router.Helper;

namespace Cracking_My_Router
{
    public class WlanFilteringDevicesSection
    {
        private readonly RouterSession _session;
        public WlanFilteringDevicesSection(RouterSession routerSession)
        {
            _session = routerSession;
        }

        public async Task<List<WlanFilter>> GetWlanFiltersAsync()
        {
            var url = "https://192.168.1.1/api/ntwk/wlanfilterone";

            var response = await _session.HttpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var json = Helper.trimResponseToValidJsonString(await response.Content.ReadAsStringAsync());

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<WlanFilter>>(json, options)!;
        }

        public async Task<bool> UpdateWlanFilterAsync(string wlanId,
            UpdateWlanFilterDto dto)
        {
            string FrequencyBand = (await this.GetWlanFiltersAsync()).First(w => w.ID == wlanId).FrequencyBand;
            var payload = new
            {
                csrf = _session.CSRF,
                data = new
                {
                    ID = wlanId,
                    FrequencyBand = FrequencyBand,
                    MACAddressControlEnabled = dto.MACAddressControlEnabled,
                    MacFilterPolicy = dto.MacFilterPolicy,

                    MacFilters = dto.MacFilters
                }
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            };

            var json = JsonSerializer.Serialize(payload, options);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _session.HttpClient.PostAsync(
                "https://192.168.1.1/api/ntwk/wlanfilterone",
                content);

            var responseJson = await response.Content.ReadAsStringAsync();
            responseJson = Helper.trimResponseToValidJsonString(responseJson, enResponseType.Object);

            response.EnsureSuccessStatusCode();

            var operationResponse = OperationResponse.FromString(responseJson);

            _session.UpdateCSRF(operationResponse!.NewCSRF);

            return operationResponse.Success;
        }
    }
}