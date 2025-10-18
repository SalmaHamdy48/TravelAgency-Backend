namespace Domain.HotelListing.Constraints;

public static class HotelConstraints
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    public const decimal MinAllowedPrice = 10m;
    public const decimal MaxAllowedPrice = 10000m;

    public static class HotelAmenities
    {
        public const string Wifi = "wifi";
        public const string Pool = "pool";
        public const string Parking = "parking";
        public const string Gym = "gym";
        public const string AirConditioning = "air_conditioning";
        public const string AirportShuttle = "airport_shuttle";
        public const string Is24HourFrontDesk = "24_hour_front_desk";
    }

    public static class HotelFreebies
    {
        public const string Breakfast = "breakfast";
        public const string FreeCancellation = "free_cancellation";
    }

}