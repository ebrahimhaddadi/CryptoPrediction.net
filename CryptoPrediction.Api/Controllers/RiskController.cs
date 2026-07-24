using CryptoPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPrediction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RiskController(IPythonRiskService service) : ControllerBase
{
    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetRisk(string symbol,
        [FromQuery] string interval = "1d",
        [FromQuery] double capital = 1000,
        [FromQuery] double riskPercent = 2.0)
    {
        try { return Ok(await service.GetRiskManagementAsync(symbol, interval, capital, riskPercent)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("chart/{symbol}")]
    public async Task<IActionResult> GetChart(string symbol,
        [FromQuery] string interval = "1d", [FromQuery] int limit = 60)
    {
        try
        {
            var bytes = await service.GetChartAsync(symbol, interval, limit);
            return File(bytes, "image/png");
        }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("smart-trade/{symbol}")]
    public async Task<IActionResult> SmartTrade(string symbol,
        [FromQuery] double capital = 1000, [FromQuery] double riskPercent = 2.0)
    {
        try { return Ok(await service.GetSmartTradeAsync(symbol, capital, riskPercent)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("trending-trades")]
    public async Task<IActionResult> TrendingTrades(
        [FromQuery] string interval = "1h",
        [FromQuery] int topN = 3,
        [FromQuery] double capital = 1000)
    {
        try { return Ok(await service.GetTrendingTradesAsync(interval, topN, capital)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
