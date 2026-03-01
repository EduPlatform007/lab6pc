using System;
using TravelBooking_Strategy.Context;
using TravelBooking_Strategy.Models;
using TravelBooking_Strategy.Strategies;

namespace TravelBooking_Strategy
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("===== STRATEGY: TRAVEL BOOKING =====");

            var ctx = new TravelBookingContext();

            Console.WriteLine("Выберите транспорт:");
            Console.WriteLine("1 - Самолет");
            Console.WriteLine("2 - Поезд");
            Console.WriteLine("3 - Автобус");

            int transport = ReadInt("Транспорт (1-3): ", 1, 3);

            if (transport == 1) ctx.SetStrategy(new PlaneCostStrategy());
            if (transport == 2) ctx.SetStrategy(new TrainCostStrategy());
            if (transport == 3) ctx.SetStrategy(new BusCostStrategy());

            int distance = ReadInt("Дистанция (км, 1..20000): ", 1, 20000);
            int passengers = ReadInt("Пассажиры (1..50): ", 1, 50);

            Console.WriteLine("Класс обслуживания:");
            Console.WriteLine("1 - Эконом");
            Console.WriteLine("2 - Бизнес");
            int cls = ReadInt("Класс (1-2): ", 1, 2);

            Console.WriteLine("Скидка:");
            Console.WriteLine("0 - Нет");
            Console.WriteLine("1 - Детская");
            Console.WriteLine("2 - Пенсионер");
            int disc = ReadInt("Скидка (0-2): ", 0, 2);

            bool baggage = ReadYesNo("Есть багаж? (y/n): ");
            bool insurance = ReadYesNo("Нужна страховка? (y/n): ");

            var req = new TripRequest
            {
                DistanceKm = distance,
                Passengers = passengers,
                Class = (ServiceClass)cls,
                Discount = (DiscountType)disc,
                HasBaggage = baggage,
                Insurance = insurance
            };

            try
            {
                decimal cost = ctx.CalculateCost(req);
                Console.WriteLine();
                Console.WriteLine("Стратегия: " + ctx.CurrentStrategyName);
                Console.WriteLine("ИТОГО стоимость: " + cost + " KZT");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine("\nEnter бас.");
            Console.ReadLine();
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();

                int v;
                if (int.TryParse(s, out v) && v >= min && v <= max)
                    return v;

                Console.WriteLine("Қате! " + min + ".." + max + " аралығы.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Trim().ToLower();

                if (s == "y" || s == "yes" || s == "да" || s == "д") return true;
                if (s == "n" || s == "no" || s == "нет" || s == "н") return false;

                Console.WriteLine("y/n деп жаз.");
            }
        }
    }
}