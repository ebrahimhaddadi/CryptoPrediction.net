namespace CryptoPrediction.Domain.Entities;

public class MarketSymbol : BaseEntity
{
    public string Name { get; set; } = string.Empty; // مثال: BTC/USDT
    public string Type { get; set; } = string.Empty; // مثال: Crypto یا Gold
    public bool IsActive { get; set; } = true;

    // Navigation Property
    public ICollection<MarketData> MarketDataList { get; set; } = new List<MarketData>();
}
