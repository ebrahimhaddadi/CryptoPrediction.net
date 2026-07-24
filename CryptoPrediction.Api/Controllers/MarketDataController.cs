using CryptoPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPrediction.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarketDataController : ControllerBase
    {
        private readonly IMarketDataSyncService _syncService;
        private readonly IPythonAnalysisService _pythonService;
        public MarketDataController(IMarketDataSyncService syncService, IPythonAnalysisService pythonService)
        {
            _syncService = syncService;
            _pythonService = pythonService;
        }

        [HttpPost("sync/{*symbol}")]
        public async Task<IActionResult> SyncMarketData(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
                return BadRequest("نماد بازار (Symbol) نمی‌تواند خالی باشد.");

            try
            {
                var isSuccess = await _syncService.SyncDataAsync(symbol);

                if (!isSuccess)
                    return NotFound($"داده‌ای برای نماد {symbol} در سرویس پایتون یافت نشد.");

                return Ok(new { Message = "داده‌ها با موفقیت دریافت و در دیتابیس ذخیره شدند." });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, $"خطا در ارتباط با سرویس پایتون: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطای داخلی سرور: {ex.Message}");
            }
        }

        // متد تستی جدید
        [HttpGet("test-python/{*symbol}")]
        public async Task<IActionResult> TestPythonApi(string symbol, [FromQuery] string timeframe = "1d", [FromQuery] int limit = 100)
        {
            // فراخوانی سرویس با پارامترهای دریافتی
            var data = await _pythonService.GetMarketDataAsync(symbol, timeframe, limit);

            if (data == null || !data.Any())
                return NotFound("داده‌ای از پایتون دریافت نشد.");

            return Ok(data);
        }
    }
}
