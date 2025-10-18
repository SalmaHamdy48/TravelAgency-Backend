namespace Application.Features.HotelListing.Dtos;

public class HotelsFilter
{
    public string? Destination { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int? Guests { get; set; }
    public int? Rooms { get; set; }

    // Optional filters
    public int? MinStars { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? HasWifi { get; set; }
    public bool? HasPool { get; set; }
    public bool? HasParking { get; set; }
    public bool? HasBreakfast { get; set; }
    public bool? HasGym { get; set; }
    public bool? HasAirportShuttle { get; set; }
    public bool? FreeCancellation { get; set; }
    public bool? HasAirConditioning { get; set; }
    public bool? Is24HourFrontDesk { get; set; }

    // ✅ Pagination properties
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}