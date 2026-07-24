using System.Text;
using System.Text.Json;
using CryptoPrediction.Application.Interfaces;

namespace CryptoPrediction.Infrastructure.Services;

public class PythonAgentService(HttpClient httpClient) : IPythonAgentService
{
    private static readonly JsonSerializerOptions _opts = new() { PropertyNameCaseInsensitive = true };

    public Task<object> DecideAsync(string symbol, string interval, int limit) =>
        GetAsync($"/agent/decide/{symbol}?interval={interval}&limit={limit}");

    public Task<object> RunPaperAsync(string symbol, string interval, int limit) =>
        PostAsync($"/agent/paper/run/{symbol}?interval={interval}&limit={limit}");

    public Task<object> GetPortfolioAsync() => GetAsync("/agent/portfolio");

    public async Task<object> ResetPortfolioAsync(double initialCash)
    {
        var res = await httpClient.PostAsync(
            $"/agent/portfolio/reset?initial_cash={initialCash}", null);
        return await ReadAsync(res);
    }

    public Task<object> CheckStopsAsync(string symbol, double? lastPrice, string interval, int limit)
    {
        var q = $"/agent/stops/{symbol}?interval={interval}&limit={limit}";
        if (lastPrice.HasValue) q += $"&last_price={lastPrice}";
        return GetAsync(q);
    }

    private async Task<object> GetAsync(string url)
    {
        var res = await httpClient.GetAsync(url);
        return await ReadAsync(res);
    }

    private async Task<object> PostAsync(string url)
    {
        var res = await httpClient.PostAsync(url,
            new StringContent("{}", Encoding.UTF8, "application/json"));
        return await ReadAsync(res);
    }

    private static async Task<object> ReadAsync(HttpResponseMessage res)
    {
        var json = await res.Content.ReadAsStringAsync();
        if (!res.IsSuccessStatusCode)
            throw new Exception($"Python API {res.StatusCode}: {json}");
        return JsonSerializer.Deserialize<object>(json, _opts)!;
    }
}
