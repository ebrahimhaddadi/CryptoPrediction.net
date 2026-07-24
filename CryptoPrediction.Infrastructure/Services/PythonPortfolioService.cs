using System.Net.Http.Json;
using System.Text.Json;
using CryptoPrediction.Application.DTOs;
using CryptoPrediction.Application.Interfaces;

namespace CryptoPrediction.Infrastructure.Services;

public class PythonPortfolioService(HttpClient httpClient) : IPythonPortfolioService
{
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<PortfolioRecommendationDto?> GetRecommendationAsync(
        string interval = "1d",
        int limit = 50,
        int days = 7,
        double capital = 1000,
        int maxItems = 5,
        double minProbability = 0.45,
        CancellationToken cancellationToken = default)
    {
        var url = $"/portfolio-recommendation?interval={interval}&limit={limit}&days={days}&capital={capital}&max_items={maxItems}&min_probability={minProbability}";
        return await httpClient.GetFromJsonAsync<PortfolioRecommendationDto>(url, _jsonOptions, cancellationToken);
    }
}
