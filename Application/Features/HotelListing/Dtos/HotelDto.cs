namespace Application.Features.HotelListing.Dtos;

public class HotelDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
    public string ImageUrl { get; set; } = default!;
    public double Rating { get; set; }
    public decimal PricePerNight { get; set; }
    public int Stars { get; set; }
    
}