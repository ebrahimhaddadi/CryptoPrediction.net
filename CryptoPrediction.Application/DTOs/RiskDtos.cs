namespace CryptoPrediction.Application.DTOs;

public record RiskManagementDto(
    string Symbol,
    double CurrentPrice,
    double StopLoss,
    double TakeProfit,
    double PositionSize,
    double PositionValueUsdt,
    double MaxLossUsdt,
    double RiskRewardRatio,
    string EnsembleSignal,
    double Confidence);

public record SmartTradeDto(
    string Symbol,
    string Action,
    string? MainTrend,
    double Confidence,
    double CurrentPrice,
    double? VolatilityAtrPct,
    Dictionary<string, double>? Entries,
    double? StopLoss,
    Dictionary<string, double>? TakeProfits,
    Dictionary<string, object>? PositionSizing,
    string? StrategyNote,
    string? Message);
