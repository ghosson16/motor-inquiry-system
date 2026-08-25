using AutoMapper;
using Motor.Inquiry.Application.DTOs;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Domain.Entities;

namespace Motor.Inquiry.Application.Profiles
{
    public class InquiryProfile : Profile
    {
        public InquiryProfile()
        {
            CreateMap<InquiryRequestDto, YaqeenCitizenRequestDto>();

            CreateMap<YaqeenCitizenResponseDto, Citizen>();
            CreateMap<YaqeenVehicleResponseDto, Vehicle>();
            CreateMap<YaqeenAddressResponseDto, Address>();

            CreateMap<YaqeenVehicleResponseDto, InquiryResponseDto>();
            CreateMap<Vehicle, InquiryResponseDto>();

            CreateMap<InquiryLog, InquiryResponseDto>()
                .IncludeMembers(src => src.Vehicle);
        }
    }
}
