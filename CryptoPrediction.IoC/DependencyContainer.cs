using CryptoPrediction.Application.Interfaces;
using CryptoPrediction.Application.Services;
using CryptoPrediction.Infrastructure.Persistence;
using CryptoPrediction.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoPrediction.IoC;

public static class DependencyContainer
{
    public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. تنظیمات دیتابیس (Infrastructure)
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // 2. HttpClient برای سرویس‌های پایتون
        var pythonBaseUrl = configuration["PythonApiSettings:BaseUrl"]!;

        services.AddHttpClient<IPythonAnalysisService, PythonAnalysisService>(client =>
            client.BaseAddress = new Uri(pythonBaseUrl));

        services.AddHttpClient<IPythonPredictionService, PythonPredictionService>(client =>
            client.BaseAddress = new Uri(pythonBaseUrl));

        services.AddHttpClient<IPythonAgentService, PythonAgentService>(client =>
            client.BaseAddress = new Uri(pythonBaseUrl));

        services.AddHttpClient<IPythonPortfolioService, PythonPortfolioService>(client =>
            client.BaseAddress = new Uri(pythonBaseUrl));

        services.AddHttpClient<IPythonRiskService, PythonRiskService>(client =>
            client.BaseAddress = new Uri(pythonBaseUrl));

        services.AddScoped<IMarketDataSyncService, MarketDataSyncService>();

        return services;
    }

}
