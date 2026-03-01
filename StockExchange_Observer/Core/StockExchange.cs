using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockExchange_Observer.Interfaces;

namespace StockExchange_Observer.Core
{
    public class StockExchange : IStockSubject
    {
        private readonly Dictionary<string, decimal> prices = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<IStockObserver>> subs = new Dictionary<string, List<IStockObserver>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> notifyCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private static void Log(string msg)
        {
            Console.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + msg);
        }

        public void Subscribe(string symbol, IStockObserver observer)
        {
            if (string.IsNullOrWhiteSpace(symbol) || observer == null) return;

            if (!subs.ContainsKey(symbol))
                subs[symbol] = new List<IStockObserver>();

            if (!subs[symbol].Contains(observer))
            {
                subs[symbol].Add(observer);
                Log("SUBSCRIBE: " + observer.Name + " -> " + symbol);
            }
        }

        public void Unsubscribe(string symbol, IStockObserver observer)
        {
            if (string.IsNullOrWhiteSpace(symbol) || observer == null) return;

            if (subs.ContainsKey(symbol) && subs[symbol].Remove(observer))
                Log("UNSUBSCRIBE: " + observer.Name + " X " + symbol);
        }

        public async Task UpdatePriceAsync(string symbol, decimal newPrice)
        {
            if (string.IsNullOrWhiteSpace(symbol)) return;

            if (newPrice <= 0)
            {
                Log("ERROR: Цена должна быть > 0. (" + symbol + " = " + newPrice + ")");
                return;
            }

            prices[symbol] = newPrice;
            Log("PRICE UPDATE: " + symbol + " = " + newPrice);

            if (!subs.ContainsKey(symbol) || subs[symbol].Count == 0)
            {
                Log("NO SUBSCRIBERS for " + symbol);
                return;
            }

            var list = subs[symbol].ToList();
            var tasks = new List<Task>();

            foreach (var ob in list)
                tasks.Add(NotifyOneAsync(ob, symbol, newPrice));

            await Task.WhenAll(tasks);
        }

        private async Task NotifyOneAsync(IStockObserver ob, string symbol, decimal price)
        {
            await Task.Delay(120);
            await ob.OnPriceChangedAsync(symbol, price);

            if (!notifyCount.ContainsKey(ob.Name))
                notifyCount[ob.Name] = 0;

            notifyCount[ob.Name]++;
        }

        public void PrintReport()
        {
            Console.WriteLine();
            Console.WriteLine("===== REPORT =====");
            Console.WriteLine();

            Console.WriteLine("Подписки по акциям:");
            if (subs.Count == 0) Console.WriteLine("  (нет подписок)");

            foreach (var kv in subs)
            {
                var names = kv.Value.Select(x => x.Name).ToList();
                Console.WriteLine("  " + kv.Key + ": " + (names.Count == 0 ? "(пусто)" : string.Join(", ", names)));
            }

            Console.WriteLine();
            Console.WriteLine("Сколько уведомлений получил каждый наблюдатель:");
            if (notifyCount.Count == 0) Console.WriteLine("  (пока 0 уведомлений)");

            foreach (var kv in notifyCount.OrderByDescending(x => x.Value))
                Console.WriteLine("  " + kv.Key + ": " + kv.Value);

            Console.WriteLine("==================");
            Console.WriteLine();
        }
    }
}