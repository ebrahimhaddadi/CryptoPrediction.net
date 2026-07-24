using System.Text.Json;
using CryptoPrediction.Application.Interfaces;

namespace CryptoPrediction.Infrastructure.Services;

public class PythonRiskService(HttpClient httpClient) : IPythonRiskService
{
    private static readonly JsonSerializerOptions _opts = new() { PropertyNameCaseInsensitive = true };

    public async Task<object> GetRiskManagementAsync(string symbol, string interval, double capital, double riskPercent)
    {
        var res = await httpClient.GetAsync(
            $"/risk-management/{symbol}?interval={interval}&capital={capital}&risk_percent={riskPercent}");
        return await ReadAsync(res);
    }

    public async Task<byte[]> GetChartAsync(string symbol, string interval, int limit)
    {
        var res = await httpClient.GetAsync(
            $"/chart/{symbol}?interval={interval}&limit={limit}");
        if (!res.IsSuccessStatusCode)
            throw new Exception($"Python API {res.StatusCode}");
        return await res.Content.ReadAsByteArrayAsync();
    }

    public async Task<object> GetSmartTradeAsync(string symbol, double capital, double riskPercent)
    {
        var res = await httpClient.GetAsync(
            $"/smart-trade/{symbol}?capital={capital}&risk_percent={riskPercent}");
        return await ReadAsync(res);
    }

    public async Task<object> GetTrendingTradesAsync(string interval, int topN, double capital)
    {
        var res = await httpClient.GetAsync(
            $"/trending-trades?interval={interval}&top_n={topN}&capital={capital}");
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
