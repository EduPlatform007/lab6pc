using System;
using TravelBooking_Strategy.Models;

namespace TravelBooking_Strategy.Strategies
{
    public class BusCostStrategy : ICostCalculationStrategy
    {
        public string Name => "Автобус";

        public decimal Calculate(TripRequest req)
        {
            decimal basePerKm = 9m;
            decimal classCoef = (req.Class == ServiceClass.Business) ? 1.2m : 1.0m;
            decimal fuelCoef = 1.08m;

            decimal baggage = req.HasBaggage ? 800m * req.Passengers : 0m;
            decimal insurance = req.Insurance ? 400m * req.Passengers : 0m;

            decimal subtotal = (req.DistanceKm * basePerKm) * classCoef * fuelCoef;
            subtotal *= req.Passengers;
            subtotal += baggage + insurance;

            subtotal = ApplyDiscount(subtotal, req.Discount);
            return Math.Round(subtotal, 2);
        }

        private decimal ApplyDiscount(decimal amount, DiscountType d)
        {
            if (d == DiscountType.Child) return amount * 0.80m;
            if (d == DiscountType.Senior) return amount * 0.85m;
            return amount;
        }
    }
}