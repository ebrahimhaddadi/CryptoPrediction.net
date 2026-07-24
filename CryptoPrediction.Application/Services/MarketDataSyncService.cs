using System;
using System.Linq;
using System.Threading.Tasks;
using CryptoPrediction.Domain.Entities;
using CryptoPrediction.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CryptoPrediction.Application.Services
{
    public class MarketDataSyncService : IMarketDataSyncService
    {
        private readonly IPythonAnalysisService _pythonAnalysisService;
        private readonly IApplicationDbContext _context;

        public MarketDataSyncService(IPythonAnalysisService pythonAnalysisService, IApplicationDbContext context)
        {
            _pythonAnalysisService = pythonAnalysisService;
            _context = context;
        }

        public async Task<bool> SyncDataAsync(string symbol)
        {
            // ۱. دریافت دیتا از سرویس پایتون
            var dataList = await _pythonAnalysisService.GetMarketDataAsync(symbol);
            if (dataList == null || !dataList.Any())
                return false;

            // ۲. بررسی وجود Symbol در دیتابیس (اگر نبود، اضافه می‌کنیم)
            var marketSymbol = await _context.MarketSymbols
                .FirstOrDefaultAsync(s => s.Name == symbol.ToUpper());

            if (marketSymbol == null)
            {
                marketSymbol = new MarketSymbol { Name = symbol.ToUpper() };
                _context.MarketSymbols.Add(marketSymbol);
                await _context.SaveChangesAsync(default); // ذخیره تا Id ساخته شود
            }

            // ۳. مپ کردن DTO ها به Entity ها و آماده‌سازی برای ذخیره
            foreach (var dto in dataList)
            {
                // بررسی تکراری نبودن دیتا (بر اساس تاریخ/زمان)
                bool exists = await _context.MarketData.AnyAsync(md => md.MarketSymbolId == marketSymbol.Id && md.Timestamp == dto.Timestamp);

                if (!exists)
                {
                    var entity = new MarketData
                    {
                        MarketSymbolId = marketSymbol.Id,
                        Timestamp = dto.Timestamp,
                        Open = dto.Open,
                        High = dto.High,
                        Low = dto.Low,
                        Close = dto.Close,
                        Volume = dto.Volume,
                        RSI = dto.Rsi,
                        EMA_20 = dto.Ema20,
                        MACD = dto.Macd
                    };
                    _context.MarketData.Add(entity);
                }
            }

            // ۴. ذخیره در دیتابیس
            await _context.SaveChangesAsync(default);
            return true;
        }
    }
}
