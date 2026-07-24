using CryptoPrediction.Application.DTOs;
using CryptoPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPrediction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PredictionController(IPythonPredictionService service) : ControllerBase
{
    [HttpPost("live")]
    public async Task<IActionResult> LivePredict([FromBody] LivePredictRequest req)
    {
        try { return Ok(await service.LivePredictAsync(req.Symbol, req.Interval, req.Limit)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPost]
    public async Task<IActionResult> Predict([FromBody] PredictRequest req)
    {
        try { return Ok(await service.PredictAsync(req.Symbol, req.FeaturesWindow)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("ensemble/{symbol}")]
    public async Task<IActionResult> Ensemble(string symbol,
        [FromQuery] string interval = "1d", [FromQuery] int limit = 100)
    {
        try { return Ok(await service.EnsemblePredictAsync(symbol, interval, limit)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
