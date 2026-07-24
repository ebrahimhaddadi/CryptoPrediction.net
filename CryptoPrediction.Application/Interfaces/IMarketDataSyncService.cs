using System.Threading.Tasks;

namespace CryptoPrediction.Application.Interfaces
{
    public interface IMarketDataSyncService
    {
        // نام متد اصلاح شد تا با کلاس MarketDataSyncService هماهنگ باشد
        Task<bool> SyncDataAsync(string symbol);
    }
}
