using System;
using TravelBooking_Strategy.Models;
using TravelBooking_Strategy.Strategies;

namespace TravelBooking_Strategy.Context
{
    public class TravelBookingContext
    {
        private ICostCalculationStrategy _strategy;

        public void SetStrategy(ICostCalculationStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal CalculateCost(TripRequest req)
        {
            if (_strategy == null)
                throw new Exception("Стратегия не выбрана!");

            return _strategy.Calculate(req);
        }

        public string CurrentStrategyName
        {
            get
            {
                if (_strategy == null) return "Не выбрана";
                return _strategy.Name;
            }
        }
    }
}