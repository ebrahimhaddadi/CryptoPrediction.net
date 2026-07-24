using CryptoPrediction.Application.DTOs;

namespace CryptoPrediction.Application.Interfaces;

public interface IPythonAnalysisService
{
    Task<List<MarketDataDto>> GetMarketDataAsync(string symbol, string timeframe = "1d", int limit = 100);
    Task<PredictionResponseDto> LivePredictAsync(string symbol, string modelType = "ensemble");
    Task<PredictionResponseDto> PredictAsync(string symbol, string modelType = "lstm", int steps = 1);
    Task<EnsemblePredictionResponseDto> EnsemblePredictAsync(string symbol, string timeframe = "1h");
}
