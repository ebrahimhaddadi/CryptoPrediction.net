namespace CryptoPrediction.Application.DTOs;

public record AgentDecideQuery(string Interval = "1d", int Limit = 100);

public record PortfolioResetRequest(double InitialCash = 10000.0);

public record AgentStopsQuery(
    double? LastPrice,
    string Interval = "1d",
    int Limit = 100);
