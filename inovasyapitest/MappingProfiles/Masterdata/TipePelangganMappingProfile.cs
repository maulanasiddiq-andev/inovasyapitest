using AutoMapper;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Models.Masterdata;

namespace inovasyapitest.MappingProfiles.Masterdata
{
    public class TipePelangganMappingProfile : Profile
    {
			public TipePelangganMappingProfile()
			{
				CreateMap<TipePelangganModel, TipePelangganDto>();
				CreateMap<TipePelangganDto, TipePelangganModel>();
				CreateMap<TipePelangganModel, ValueDisplayDto>()
					.ForMember(
						dest => dest.Value,
						opt => opt.MapFrom(src => $"{src.TipePelangganId}")
					)
					.ForMember(
						dest => dest.Display,
						opt => opt.MapFrom(src => $"{src.Nama}")
					);
			}
		}
}