using CryptoPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CryptoPrediction.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<MarketSymbol> MarketSymbols { get; }
    DbSet<MarketData> MarketData { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
