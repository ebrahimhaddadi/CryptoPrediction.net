namespace CryptoPrediction.Application.Interfaces;

public interface IPythonAgentService
{
    Task<object> DecideAsync(string symbol, string interval, int limit);
    Task<object> RunPaperAsync(string symbol, string interval, int limit);
    Task<object> GetPortfolioAsync();
    Task<object> ResetPortfolioAsync(double initialCash);
    Task<object> CheckStopsAsync(string symbol, double? lastPrice, string interval, int limit);
}
