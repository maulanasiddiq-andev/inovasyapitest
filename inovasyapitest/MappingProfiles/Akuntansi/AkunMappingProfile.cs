using AutoMapper;
using inovasyapitest.Dtos.Akuntansi;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Models.Akuntansi;

namespace inovasyapitest.MappingProfiles.Akuntansi
{
    public class AkunMappingProfile : Profile
    {
        public AkunMappingProfile()
        {
            CreateMap<AkunModel, AkunDto>();
            CreateMap<AkunDto, AkunModel>();
            CreateMap<AkunModel, ValueDisplayDto>()
                .ForMember(
                    dest => dest.Value,
                    opt => opt.MapFrom(src => $"{src.AkunId}")
                    )
                .ForMember(
                    dest => dest.Display,
                    opt => opt.MapFrom(src => $"{src.Nama}")
                    );
        }
    }
}