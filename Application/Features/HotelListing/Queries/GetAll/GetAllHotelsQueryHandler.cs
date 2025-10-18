using Application.Abstractions.Messaging;
using Application.Abstractions.Repositories;
using Application.Features.HotelListing.Dtos;
using Application.Features.HotelListing.Specifications;
using AutoMapper;
using Domain.HotelListing.Entities;
using SharedKernel;

namespace Application.Features.HotelListing.Queries.GetAll;

public class GetAllHotelsQueryHandler 
    : IQueryHandler<GetAllHotelsQuery, PaginatedResponse<HotelDto>>
{
    private readonly IReadRepository<Hotel> _hotelRepository;
    private readonly IMapper _mapper;

    public GetAllHotelsQueryHandler(IReadRepository<Hotel> hotelRepository, IMapper mapper)
    {
        _hotelRepository = hotelRepository;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedResponse<HotelDto>>> Handle(GetAllHotelsQuery request, CancellationToken cancellationToken)
    {
        var spec = new HotelsSpec(request.Filter);

        var hotels = await _hotelRepository.ListAsync(spec, cancellationToken);
        var totalCount = await _hotelRepository.CountAsync(spec, cancellationToken);

        var mappedHotels = _mapper.Map<List<HotelDto>>(hotels);

        return Result.Success(
            new PaginatedResponse<HotelDto>(
                mappedHotels,
                totalCount,
                request.Filter.Page,
                request.Filter.PageSize
            )
        );
    }
}