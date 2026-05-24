using System.Text.Json;

namespace Cracking_My_Router
{
    public class DevicesInfoSection
    {
        private readonly RouterSession _session;
        public DevicesInfoSection(RouterSession routerSession)
        {
            _session = routerSession;
        }

        public static async Task<List<DeviceInfo>> GetAll(RouterSession routerSession)
        {
            var url = "https://192.168.1.1/api/system/HostInfo";

            var response = await routerSession.HttpClient.GetStringAsync(url);

            string json = Helper.trimResponseToValidJsonString(response);

            var result = JsonSerializer.Deserialize<List<DeviceInfo>>(json);

            return result ?? new List<DeviceInfo>();
        }


        public async Task<List<DeviceInfo>> GetAll()
        {
            var url = "https://192.168.1.1/api/system/HostInfo";

            var response = await _session.HttpClient.GetStringAsync(url);

            string json = Helper.trimResponseToValidJsonString(response);

            var result = JsonSerializer.Deserialize<List<DeviceInfo>>(json);

            return result ?? new List<DeviceInfo>();
        }

        public async Task<List<DeviceInfo>> GetActive()
        {
            return (await GetAll()).Where(d => d.isActive()).ToList();
        }
        public async Task<List<DeviceInfo>> GetInActive()
        {
            return (await GetAll()).Where(d => !d.isActive()).ToList();
        }
    }
}