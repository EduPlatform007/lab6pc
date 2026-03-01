using System;
using System.Threading.Tasks;
using StockExchange_Observer.Interfaces;

namespace StockExchange_Observer.Observers
{
    public class TradingRobotObserver : IStockObserver
    {
        public string Name { get; }

        private decimal buyBelow;
        private decimal sellAbove;
        private bool hasPosition;

        public TradingRobotObserver(string name, decimal buyBelow, decimal sellAbove)
        {
            Name = name;
            this.buyBelow = buyBelow;
            this.sellAbove = sellAbove;
            hasPosition = false;
        }

        public Task OnPriceChangedAsync(string symbol, decimal newPrice)
        {
            if (!hasPosition && newPrice <= buyBelow)
            {
                hasPosition = true;
                Console.WriteLine("РОБОТ " + Name + ": BUY " + symbol + " по " + newPrice + " (<= " + buyBelow + ")");
            }
            else if (hasPosition && newPrice >= sellAbove)
            {
                hasPosition = false;
                Console.WriteLine("РОБОТ " + Name + ": SELL " + symbol + " по " + newPrice + " (>= " + sellAbove + ")");
            }
            else
            {
                Console.WriteLine("РОБОТ " + Name + ": держу " + symbol + ", цена " + newPrice);
            }

            return Task.CompletedTask;
        }
    }
}