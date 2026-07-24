using System;

namespace CryptoPrediction.Domain.Entities;

public class MarketData : BaseEntity
{
    public int MarketSymbolId { get; set; }
    public MarketSymbol MarketSymbol { get; set; } = null!;

    public DateTime Timestamp { get; set; } // زمان کندل

    // OHLCV
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public decimal Volume { get; set; }

    // اندیکاتورهای دریافتی از پایتون
    public decimal? RSI { get; set; }
    public decimal? EMA_20 { get; set; }
    public decimal? MACD { get; set; }

    // در صورت نیاز فیلدهای قدیمی (مثل SMA_20) را می‌توانید حذف کنید یا نگه دارید.
}
