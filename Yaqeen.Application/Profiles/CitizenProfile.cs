using AutoMapper;
using Yaqeen.Application.DTOs.Citizen;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Application.Profiles
{
    public class CitizenProfile : Profile
    {
        public CitizenProfile()
        {
            CreateMap<Citizen, CitizenResponseDto>();

            CreateMap<Address, AddressResponseDto>();
        }
    }
}
