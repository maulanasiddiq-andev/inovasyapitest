using AutoMapper;
using inovasyapitest.Dtos.Akuntansi;
using inovasyapitest.Models.Akuntansi;

namespace inovasyapitest.MappingProfiles.Akuntansi
{
    public class PajakMappingProfile : Profile
    {
        public PajakMappingProfile()
        {
            CreateMap<PajakModel, PajakDto>();
            CreateMap<PajakDto, PajakModel>();
            // CreateMap<PajakModel, ValueDisplayDto>()
            //     .ForMember(
            //         dest => dest.Value,
            //         opt => opt.MapFrom(src => $"{src.PajakId}")
            //         )
            //     .ForMember(
            //         dest => dest.Display,
            //         opt => opt.MapFrom(src => $"{src.Nama}")
            //         );
        }
    }
}