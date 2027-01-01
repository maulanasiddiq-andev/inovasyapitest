using AutoMapper;
using inovasyapitest.Dtos.Akuntansi;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Models.Akuntansi;

namespace inovasyapitest.MappingProfiles.Akuntansi
{
    public class JenisAkunMappingProfile : Profile
    {
        public JenisAkunMappingProfile()
        {
            CreateMap<JenisAkunModel, JenisAkunDto>();
            CreateMap<JenisAkunModel, ValueDisplayDto>()
                .ForMember(
                    dest => dest.Value,
                    opt => opt.MapFrom(src => $"{src.JenisAkunId}")
                    )
                .ForMember(
                    dest => dest.Display,
                    opt => opt.MapFrom(src => $"{src.Nama}")
                    );
        }
    }
}