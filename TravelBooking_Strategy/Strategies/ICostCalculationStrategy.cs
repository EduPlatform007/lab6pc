using TravelBooking_Strategy.Models;

namespace TravelBooking_Strategy.Strategies
{
    public interface ICostCalculationStrategy
    {
        string Name { get; }
        decimal Calculate(TripRequest req);
    }
}