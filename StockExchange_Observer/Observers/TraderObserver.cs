using System;
using System.Threading.Tasks;
using StockExchange_Observer.Interfaces;

namespace StockExchange_Observer.Observers
{
    public class TraderObserver : IStockObserver
    {
        public string Name { get; }

        public TraderObserver(string name)
        {
            Name = name;
        }

        public Task OnPriceChangedAsync(string symbol, decimal newPrice)
        {
            Console.WriteLine("Трейдер " + Name + ": " + symbol + " новая цена = " + newPrice);
            return Task.CompletedTask;
        }
    }
}