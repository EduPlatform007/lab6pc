using System.Threading.Tasks;

namespace StockExchange_Observer.Interfaces
{
    public interface IStockObserver
    {
        string Name { get; }
        Task OnPriceChangedAsync(string symbol, decimal newPrice);
    }
}