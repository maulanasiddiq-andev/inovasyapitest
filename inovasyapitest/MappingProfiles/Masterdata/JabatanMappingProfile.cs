using AutoMapper;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Models.Masterdata;

namespace inovasyapitest.MappingProfiles.Masterdata
{
    public class JabatanMappingProfile : Profile
    {
        public JabatanMappingProfile()
        {
            CreateMap<JabatanModel, JabatanDto>();
            CreateMap<JabatanDto, JabatanModel>();
            CreateMap<JabatanModel, ValueDisplayDto>()
                .ForMember(
                    dest => dest.Value,
                    opt => opt.MapFrom(src => $"{src.JabatanId}")
                    )
                .ForMember(
                    dest => dest.Display,
                    opt => opt.MapFrom(src => $"{src.Nama}")
                    );
        }
    }
}