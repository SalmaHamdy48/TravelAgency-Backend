
using AutoMapper;
using Application.Features.HotelListing.Dtos;
using Domain.HotelListing.Entities;

namespace Application.Mapping.HotelListing
{
    public class HotelProfile : Profile
    {
        public HotelProfile()
        {
            CreateMap<Hotel, HotelDto>().ReverseMap();
            CreateMap<Hotel, GetHotelDto>().ReverseMap();
        }
    }
}