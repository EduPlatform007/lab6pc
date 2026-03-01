using System.Threading.Tasks;

namespace StockExchange_Observer.Interfaces
{
    public interface IStockSubject
    {
        void Subscribe(string symbol, IStockObserver observer);
        void Unsubscribe(string symbol, IStockObserver observer);
        Task UpdatePriceAsync(string symbol, decimal newPrice);
        void PrintReport();
    }
}