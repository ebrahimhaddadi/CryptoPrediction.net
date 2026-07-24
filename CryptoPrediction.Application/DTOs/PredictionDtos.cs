namespace CryptoPrediction.Application.DTOs;

public record LivePredictRequest(
    string Symbol = "BTCUSDT",
    string Interval = "1d",
    int Limit = 120);

public record PredictRequest(
    string Symbol,
    double[][] FeaturesWindow);

public record EnsemblePredictQuery(
    string Interval = "1d",
    int Limit = 100);
