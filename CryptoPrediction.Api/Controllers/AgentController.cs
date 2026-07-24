using CryptoPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPrediction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentController(IPythonAgentService service) : ControllerBase
{
    [HttpGet("decide/{symbol}")]
    public async Task<IActionResult> Decide(string symbol,
        [FromQuery] string interval = "1d", [FromQuery] int limit = 100)
    {
        try { return Ok(await service.DecideAsync(symbol, interval, limit)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPost("paper/run/{symbol}")]
    public async Task<IActionResult> RunPaper(string symbol,
        [FromQuery] string interval = "1d", [FromQuery] int limit = 100)
    {
        try { return Ok(await service.RunPaperAsync(symbol, interval, limit)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("portfolio")]
    public async Task<IActionResult> GetPortfolio()
    {
        try { return Ok(await service.GetPortfolioAsync()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPost("portfolio/reset")]
    public async Task<IActionResult> ResetPortfolio([FromQuery] double initialCash = 10000)
    {
        try { return Ok(await service.ResetPortfolioAsync(initialCash)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("stops/{symbol}")]
    public async Task<IActionResult> CheckStops(string symbol,
        [FromQuery] double? lastPrice, [FromQuery] string interval = "1d", [FromQuery] int limit = 100)
    {
        try { return Ok(await service.CheckStopsAsync(symbol, lastPrice, interval, limit)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
