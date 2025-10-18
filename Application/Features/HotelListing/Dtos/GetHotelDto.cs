namespace Application.Features.HotelListing.Dtos;

public class GetHotelDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
    public string Address { get; set; } = default!;
    public int Stars { get; set; }
    public double Rating { get; set; }
    public decimal PricePerNight { get; set; }
    public string Currency { get; set; } = "USD";
    public string ImageUrl { get; set; } = default!;
    public List<string>? Gallery { get; set; }

    // Amenities
    public bool HasWifi { get; set; }
    public bool HasPool { get; set; }
    public bool HasParking { get; set; }
    public bool HasBreakfast { get; set; }
    public bool HasGym { get; set; }
    public bool HasAirportShuttle { get; set; }
    public bool FreeCancellation { get; set; }
    public bool HasAirConditioning { get; set; }
    public bool Is24HourFrontDesk { get; set; }
}