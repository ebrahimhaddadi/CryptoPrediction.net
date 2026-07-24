namespace CryptoPrediction.Application.DTOs;

public class PortfolioItemDto
{
    public string Symbol { get; set; } = string.Empty;
    public double? Probability { get; set; }
    public double? ExpectedReturn { get; set; }
    public string? Direction { get; set; }
    public double? SuggestedWeight { get; set; }
    public double? SuggestedAmount { get; set; }
    public string? Reason { get; set; }
}

public class PortfolioRecommendationDto
{
    public DateTime GeneratedAt { get; set; }
    public string Interval { get; set; } = string.Empty;
    public int Days { get; set; }
    public double Capital { get; set; }
    public int Count { get; set; }
    public List<PortfolioItemDto> Items { get; set; } = [];
    public double TotalExpectedReturn { get; set; }
    public string? Note { get; set; }
}
