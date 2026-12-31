using AutoMapper;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Models.Masterdata;

namespace inovasyapitest.MappingProfiles.Masterdata
{
    public class TenantMappingProfile : Profile
	{
		public TenantMappingProfile()
		{
			CreateMap<TenantModel, TenantDto>();
            CreateMap<TenantDto, TenantModel>();
            // CreateMap<TenantModel, ValueDisplayDto>()
				// .ForMember(
				// 	dest => dest.Value,
				// 	opt => opt.MapFrom(src => $"{src.TenantId}")
				// )
				// .ForMember(
				// 	dest => dest.Display,
				// 	opt => opt.MapFrom(src => $"{src.Nama}")
				// );
		}
	}
}