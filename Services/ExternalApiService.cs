using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace XpSmartAdvisor.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _config;

        public ExternalApiService(HttpClient client, IConfiguration config)
        {
            _client = client;
            _config = config;
        }

        public async Task<decimal?> GetUsdToBrlRateAsync()
        {
            var url = _config["ExternalApis:ExchangeRate"] + "?base=USD&symbols=BRL";
            try
            {
                var res = await _client.GetFromJsonAsync<ExchangeRateResponse>(url);
                if (res?.Rates != null && res.Rates.TryGetValue("BRL", out var brl))
                {
                    return brl;
                }
            }
            catch
            {
                // ignore for demo
            }
            return null;
        }

        private class ExchangeRateResponse
        {
            public Dictionary<string, decimal> Rates { get; set; }
            public string Base { get; set; }
            public string Date { get; set; }
        }
    }
}
