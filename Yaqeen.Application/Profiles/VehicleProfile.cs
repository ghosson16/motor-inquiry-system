using AutoMapper;
using Yaqeen.Application.DTOs.Vehicle;
using Yaqeen.Domain.Entities;

namespace Yaqeen.Application.Profiles
{
    public class VehicleProfile : Profile
    {
        public VehicleProfile() 
        {
            CreateMap<SequenceNumberRequestDto, Vehicle>();
            CreateMap<PlateRequestDto, Vehicle>();

            CreateMap<Vehicle, VehicleResponseDto>();
        }
    }
}
