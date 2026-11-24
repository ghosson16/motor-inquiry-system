using AutoMapper;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.DTOs.Inquiry;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Application.Profiles
{
    public class InquiryProfile : Profile
    {
        public InquiryProfile()
        {
            CreateMap<InquiryRequestDto, YaqeenCitizenRequestDto>();

            CreateMap<YaqeenCitizenResponseDto, Citizen>();
            CreateMap<YaqeenAddressResponseDto, Address>();
            CreateMap<YaqeenVehicleResponseDto, Vehicle>()
                .ForMember(dest => dest.Make, opt => opt.Ignore())
                .ForMember(dest => dest.Model, opt => opt.Ignore());

            CreateMap<Citizen, CitizenDto>();
            CreateMap<Address, AddressDto>();
            CreateMap<Vehicle, VehicleDto>();

            CreateMap<InquiryLog, InquiryResponseDto>()
                .ForMember(dest => dest.Citizen, Opt => Opt.MapFrom(src => src.Citizen))
                .ForMember(dest => dest.Addresses, Opt => Opt.MapFrom(src => src.Citizen.Addresses))
                .ForMember(dest => dest.Vehicle, Opt => Opt.MapFrom(src => src.Vehicle));
        }
    }
}
