namespace CryptoPrediction.Application.Interfaces;

public interface IPythonRiskService
{
    Task<object> GetRiskManagementAsync(string symbol, string interval, double capital, double riskPercent);
    Task<byte[]> GetChartAsync(string symbol, string interval, int limit);
    Task<object> GetSmartTradeAsync(string symbol, double capital, double riskPercent);
    Task<object> GetTrendingTradesAsync(string interval, int topN, double capital);
}
