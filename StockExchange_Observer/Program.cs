using System;
using System.Threading.Tasks;
using StockExchange_Observer.Core;
using StockExchange_Observer.Observers;

namespace StockExchange_Observer
{
    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("===== OBSERVER: STOCK EXCHANGE =====");

            var exchange = new StockExchange();

            var traderA = new TraderObserver("Aidar");
            var traderB = new TraderObserver("Temirlan");
            var robot = new TradingRobotObserver("Robo-1", 95m, 115m);
            var email = new EmailNotifierObserver("Mail-Notify", 120m);

            exchange.Subscribe("AAPL", traderA);
            exchange.Subscribe("AAPL", robot);

            exchange.Subscribe("TSLA", traderB);
            exchange.Subscribe("TSLA", robot);
            exchange.Subscribe("TSLA", email);

            exchange.Subscribe("GOOG", traderA);
            exchange.Unsubscribe("GOOG", traderA);

            Console.WriteLine("\nИмитация торгов...");

            decimal[] pricesAAPL = { 110m, 98m, 92m, 116m, 121m };
            decimal[] pricesTSLA = { 130m, 125m, 119m, 122m, 118m };

            for (int i = 0; i < 5; i++)
            {
                await exchange.UpdatePriceAsync("AAPL", pricesAAPL[i]);
                await exchange.UpdatePriceAsync("TSLA", pricesTSLA[i]);
                await exchange.UpdatePriceAsync("GOOG", 150m + i);

                await Task.Delay(250);
            }

            exchange.PrintReport();

            Console.WriteLine("Enter бас.");
            Console.ReadLine();
        }
    }
}