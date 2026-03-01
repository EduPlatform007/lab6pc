using System;
using TravelBooking_Strategy.Models;

namespace TravelBooking_Strategy.Strategies
{
    public class TrainCostStrategy : ICostCalculationStrategy
    {
        public string Name => "Поезд";

        public decimal Calculate(TripRequest req)
        {
            decimal basePerKm = 18m;
            decimal classCoef = (req.Class == ServiceClass.Business) ? 1.4m : 1.0m;
            decimal feeCoef = 1.05m;

            decimal baggage = req.HasBaggage ? 1500m * req.Passengers : 0m;
            decimal insurance = req.Insurance ? 800m * req.Passengers : 0m;

            decimal subtotal = (req.DistanceKm * basePerKm) * classCoef * feeCoef;
            subtotal *= req.Passengers;
            subtotal += baggage + insurance;

            subtotal = ApplyDiscount(subtotal, req.Discount);
            return Math.Round(subtotal, 2);
        }

        private decimal ApplyDiscount(decimal amount, DiscountType d)
        {
            if (d == DiscountType.Child) return amount * 0.90m;
            if (d == DiscountType.Senior) return amount * 0.88m;
            return amount;
        }
    }
}