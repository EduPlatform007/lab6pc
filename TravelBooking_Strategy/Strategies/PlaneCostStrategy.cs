using System;
using TravelBooking_Strategy.Models;

namespace TravelBooking_Strategy.Strategies
{
    public class PlaneCostStrategy : ICostCalculationStrategy
    {
        public string Name => "Самолет";

        public decimal Calculate(TripRequest req)
        {
            decimal basePerKm = 45m;
            decimal classCoef = (req.Class == ServiceClass.Business) ? 1.8m : 1.0m;
            decimal taxCoef = 1.12m;

            decimal baggage = req.HasBaggage ? 3500m * req.Passengers : 0m;
            decimal insurance = req.Insurance ? 1500m * req.Passengers : 0m;

            decimal subtotal = (req.DistanceKm * basePerKm) * classCoef * taxCoef;
            subtotal *= req.Passengers;
            subtotal += baggage + insurance;

            subtotal = ApplyDiscount(subtotal, req.Discount);
            return Math.Round(subtotal, 2);
        }

        private decimal ApplyDiscount(decimal amount, DiscountType d)
        {
            if (d == DiscountType.Child) return amount * 0.85m;
            if (d == DiscountType.Senior) return amount * 0.90m;
            return amount;
        }
    }
}