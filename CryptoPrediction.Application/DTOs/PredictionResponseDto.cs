// CryptoPrediction.Application/DTOs/PredictionResponseDto.cs
using System.Text.Json.Serialization;

namespace CryptoPrediction.Application.DTOs;

public class PredictionResponseDto
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("predicted_price")]
    public decimal? PredictedPrice { get; set; }

    [JsonPropertyName("direction")]
    public string? Direction { get; set; }

    [JsonPropertyName("confidence")]
    public double? Confidence { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime? Timestamp { get; set; }
}

public class EnsemblePredictionResponseDto
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("ensemble_prediction")]
    public decimal? EnsemblePrediction { get; set; }

    [JsonPropertyName("direction")]
    public string? Direction { get; set; }

    [JsonPropertyName("confidence")]
    public double? Confidence { get; set; }

    [JsonPropertyName("model_predictions")]
    public Dictionary<string, decimal>? ModelPredictions { get; set; }
}
