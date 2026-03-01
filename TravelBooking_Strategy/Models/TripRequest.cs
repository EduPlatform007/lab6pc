namespace TravelBooking_Strategy.Models
{
    public enum ServiceClass
    {
        Economy = 1,
        Business = 2
    }

    public enum DiscountType
    {
        None = 0,
        Child = 1,
        Senior = 2
    }

    public class TripRequest
    {
        public int DistanceKm { get; set; }
        public int Passengers { get; set; }
        public ServiceClass Class { get; set; }
        public DiscountType Discount { get; set; }
        public bool HasBaggage { get; set; }
        public bool Insurance { get; set; }
    }
}