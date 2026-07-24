namespace CryptoPrediction.Application.Interfaces;

public interface IPythonPredictionService
{
    Task<object> LivePredictAsync(string symbol, string interval, int limit);
    Task<object> PredictAsync(string symbol, double[][] featuresWindow);
    Task<object> EnsemblePredictAsync(string symbol, string interval, int limit);
}
