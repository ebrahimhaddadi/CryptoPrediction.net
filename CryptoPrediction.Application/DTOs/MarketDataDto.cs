using System;
using System.Text.Json.Serialization;

namespace CryptoPrediction.Application.DTOs
{
    public class MarketDataDto
    {
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonPropertyName("open")]
        public decimal Open { get; set; }

        [JsonPropertyName("high")]
        public decimal High { get; set; }

        [JsonPropertyName("low")]
        public decimal Low { get; set; }

        [JsonPropertyName("close")]
        public decimal Close { get; set; }

        [JsonPropertyName("volume")]
        public decimal Volume { get; set; }

        // اصلاح نام به Ema20
        [JsonPropertyName("ema_20")]
        public decimal? Ema20 { get; set; }

        // اصلاح نام به Rsi
        [JsonPropertyName("rsi")]
        public decimal? Rsi { get; set; }

        // اضافه کردن Macd برای دریافت کامل دیتا از پایتون
        [JsonPropertyName("macd")]
        public decimal? Macd { get; set; }
    }
}
