using Application.Abstractions.Messaging;
using Application.Features.HotelListing.Dtos;
using SharedKernel;

namespace Application.Features.HotelListing.Queries.GetAll;

public record GetAllHotelsQuery(HotelsFilter Filter)
    : IQuery<PaginatedResponse<HotelDto>>;