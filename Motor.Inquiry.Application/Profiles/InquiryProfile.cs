using AutoMapper;
using Motor.Inquiry.Application.DTOs;
using Motor.Inquiry.Application.DTOs.External;

namespace Motor.Inquiry.Application.Profiles
{
    public class InquiryProfile : Profile
    {
        public InquiryProfile()
        {
            CreateMap<InquiryRequestDto, YaqeenCitizenRequestDto>();

            CreateMap<YaqeenVehicleResponseDto, InquiryResponseDto>();

        }
    }
}
