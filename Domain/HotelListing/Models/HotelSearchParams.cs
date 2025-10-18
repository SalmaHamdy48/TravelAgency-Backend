namespace Domain.HotelListing.Models;

public class HotelSearchParams
{
    public string Destination { get; set; } = string.Empty;
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int? Guests { get; set; }
    public int? Rooms { get; set; }

    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public int? Rating { get; set; }

    public List<string>? Amenities { get; set; }
    public List<string>? Freebies { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}