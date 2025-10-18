// using Application.Features.HotelListing.Dtos;
// using AutoMapper;
// using Domain.HotelListing.Entities;
// using MediatR;
// using Ardalis.Specification;
//
// namespace Application.Features.HotelListing.Queries.GetById;
//
// public class GetHotelByIdQueryHandler : IRequestHandler<GetHotelByIdQuery, GetHotelDto?>
// {
//     private readonly IRepositoryBase<Hotel> _repository;
//     private readonly IMapper _mapper;
//
//     public GetHotelByIdQueryHandler(IRepositoryBase<Hotel> repository, IMapper mapper)
//     {
//         _repository = repository;
//         _mapper = mapper;
//     }
//
//     public async Task<GetHotelDto?> Handle(GetHotelByIdQuery request, CancellationToken cancellationToken)
//     {
//         var hotel = await _repository.GetByIdAsync(request.Id, cancellationToken);
//
//         if (hotel == null)
//             return null;
//
//         return _mapper.Map<GetHotelDto>(hotel);
//     }
// }