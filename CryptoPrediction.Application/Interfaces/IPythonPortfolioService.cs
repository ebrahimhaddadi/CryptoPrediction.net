using CryptoPrediction.Application.DTOs;

namespace CryptoPrediction.Application.Interfaces;

public interface IPythonPortfolioService
{
    Task<PortfolioRecommendationDto?> GetRecommendationAsync(
        string interval = "1d",
        int limit = 50,
        int days = 7,
        double capital = 1000,
        int maxItems = 5,
        double minProbability = 0.45,
        CancellationToken cancellationToken = default);
}
