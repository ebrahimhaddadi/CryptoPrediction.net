using CryptoPrediction.Application.Interfaces;
using CryptoPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CryptoPrediction.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<MarketSymbol> MarketSymbols => Set<MarketSymbol>();
    public DbSet<MarketData> MarketData => Set<MarketData>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // اعمال تنظیمات کانفیگ (Fluent API) در صورت وجود
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
}
