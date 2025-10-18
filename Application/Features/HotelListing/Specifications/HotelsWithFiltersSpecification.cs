using Ardalis.Specification;
using Domain.HotelListing.Entities;
using Application.Features.HotelListing.Dtos;
using Application.Features.HotelListing.Dtos;
using Application.Abstractions.Messaging;
using SharedKernel;

namespace Application.Features.HotelListing.Specifications;

public class HotelsSpec : Specification<Hotel>
{
    public HotelsSpec(HotelsFilter filter)
    {
        Query.AsNoTracking();

        if (!string.IsNullOrEmpty(filter.Destination))
            Query.Where(h => h.City.Contains(filter.Destination) || h.Country.Contains(filter.Destination));

        if (filter.MinStars.HasValue)
            Query.Where(h => h.Stars >= filter.MinStars.Value);

        if (filter.MinPrice.HasValue)
            Query.Where(h => h.PricePerNight >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            Query.Where(h => h.PricePerNight <= filter.MaxPrice.Value);

        if (filter.HasWifi == true)
            Query.Where(h => h.Amenities.Contains("wifi"));

        if (filter.HasPool == true)
            Query.Where(h => h.Amenities.Contains("pool"));

        if (filter.HasParking == true)
            Query.Where(h => h.Amenities.Contains("parking"));

        if (filter.HasBreakfast == true)
            Query.Where(h => h.Freebies.Contains("breakfast"));

        if (filter.HasGym == true)
            Query.Where(h => h.Amenities.Contains("gym"));

        if (filter.HasAirportShuttle == true)
            Query.Where(h => h.Amenities.Contains("airport_shuttle"));

        if (filter.FreeCancellation == true)
            Query.Where(h => h.Freebies.Contains("free_cancellation"));

        if (filter.HasAirConditioning == true)
            Query.Where(h => h.Amenities.Contains("air_conditioning"));

        if (filter.Is24HourFrontDesk == true)
            Query.Where(h => h.Amenities.Contains("24_hour_front_desk"));

        // Pagination
        if (filter.PageSize > 0)
        {
            Query.Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize);
        }
    }
}