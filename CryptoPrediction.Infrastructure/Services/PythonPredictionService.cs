using System.Text;
using System.Text.Json;
using CryptoPrediction.Application.Interfaces;

namespace CryptoPrediction.Infrastructure.Services;

public class PythonPredictionService(HttpClient httpClient) : IPythonPredictionService
{
    private static readonly JsonSerializerOptions _opts = new() { PropertyNameCaseInsensitive = true };

    public async Task<object> LivePredictAsync(string symbol, string interval, int limit)
    {
        var body = JsonSerializer.Serialize(new { symbol, interval, limit });
        var res = await httpClient.PostAsync("/predict/live",
            new StringContent(body, Encoding.UTF8, "application/json"));
        return await ReadAsync(res);
    }

    public async Task<object> PredictAsync(string symbol, double[][] featuresWindow)
    {
        var body = JsonSerializer.Serialize(new { symbol, features_window = featuresWindow });
        var res = await httpClient.PostAsync("/predict",
            new StringContent(body, Encoding.UTF8, "application/json"));
        return await ReadAsync(res);
    }

    public async Task<object> EnsemblePredictAsync(string symbol, string interval, int limit)
    {
        var res = await httpClient.GetAsync(
            $"/ensemble/predict/{symbol}?interval={interval}&limit={limit}");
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
