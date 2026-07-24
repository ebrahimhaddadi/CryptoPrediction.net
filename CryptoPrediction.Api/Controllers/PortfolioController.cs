using CryptoPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoPrediction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController(IPythonPortfolioService portfolioService) : ControllerBase
{
    [HttpGet("recommendation")]
    public async Task<IActionResult> GetRecommendation(
        [FromQuery] string interval = "1d",
        [FromQuery] int limit = 50,
        [FromQuery] int days = 7,
        [FromQuery] double capital = 1000,
        [FromQuery] int maxItems = 5,
        [FromQuery] double minProbability = 0.45,
        CancellationToken cancellationToken = default)
    {
        var result = await portfolioService.GetRecommendationAsync(interval, limit, days, capital, maxItems, minProbability, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
