using System;
using System.Threading.Tasks;
using StockExchange_Observer.Interfaces;

namespace StockExchange_Observer.Observers
{
    public class EmailNotifierObserver : IStockObserver
    {
        public string Name { get; }
        private decimal minPrice;

        public EmailNotifierObserver(string name, decimal minPriceFilter)
        {
            Name = name;
            minPrice = minPriceFilter;
        }

        public Task OnPriceChangedAsync(string symbol, decimal newPrice)
        {
            if (newPrice >= minPrice)
                Console.WriteLine("Email(" + Name + "): ALERT! " + symbol + " достиг " + newPrice + " (>= " + minPrice + ")");

            return Task.CompletedTask;
        }
    }
}