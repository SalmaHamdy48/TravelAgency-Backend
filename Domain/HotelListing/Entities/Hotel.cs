namespace Domain.HotelListing.Entities;

public class Hotel
{
    public int Id { get; set; }

    // Basic Info
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
    public string Address { get; set; } = default!;

    // Ratings
    public int Stars { get; set; }
    public double Rating { get; set; }

    // Pricing
    public decimal PricePerNight { get; set; }
    public string Currency { get; set; } = "USD";

    // Media
    public string ImageUrl { get; set; } = default!;
    public ICollection<string> Gallery { get; set; } = new List<string>();

    // Filters
    public ICollection<string> Amenities { get; set; } = new List<string>();
    public ICollection<string> Freebies { get; set; } = new List<string>();

    // Meta
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}