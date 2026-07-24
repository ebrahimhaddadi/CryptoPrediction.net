using System.Net.Http.Json;
using System.Text.Json;
using CryptoPrediction.Application.DTOs;
using CryptoPrediction.Application.Interfaces;

namespace CryptoPrediction.Infrastructure.Services;

public class PythonAnalysisService : IPythonAnalysisService
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public PythonAnalysisService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<List<MarketDataDto>> GetMarketDataAsync(string symbol, string timeframe = "1d", int limit = 100)
    {
        var url = $"/api/data/{symbol.Replace("/", "-")}?timeframe={timeframe}&limit={limit}";
        var response = await _httpClient.GetAsync(url);
        var rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Python API Error: {response.StatusCode}. Details: {rawJson}");

        var apiResponse = JsonSerializer.Deserialize<PythonApiResponseDto>(rawJson, _jsonOptions);
        return apiResponse?.Data ?? [];
    }

    public async Task<PredictionResponseDto> LivePredictAsync(string symbol, string modelType = "ensemble")
    {
        var body = new { symbol, model_type = modelType };
        var response = await _httpClient.PostAsJsonAsync("/predict/live", body);
        var rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Python API Error: {response.StatusCode}. Details: {rawJson}");

        return JsonSerializer.Deserialize<PredictionResponseDto>(rawJson, _jsonOptions)
            ?? throw new Exception("Empty prediction response");
    }

    public async Task<PredictionResponseDto> PredictAsync(string symbol, string modelType = "lstm", int steps = 1)
    {
        var body = new { symbol, model_type = modelType, steps };
        var response = await _httpClient.PostAsJsonAsync("/predict", body);
        var rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Python API Error: {response.StatusCode}. Details: {rawJson}");

        return JsonSerializer.Deserialize<PredictionResponseDto>(rawJson, _jsonOptions)
            ?? throw new Exception("Empty prediction response");
    }

    public async Task<EnsemblePredictionResponseDto> EnsemblePredictAsync(string symbol, string timeframe = "1h")
    {
        var url = $"/ensemble/predict/{symbol}?timeframe={timeframe}";
        var response = await _httpClient.GetAsync(url);
        var rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Python API Error: {response.StatusCode}. Details: {rawJson}");

        return JsonSerializer.Deserialize<EnsemblePredictionResponseDto>(rawJson, _jsonOptions)
            ?? throw new Exception("Empty ensemble response");
    }
}
