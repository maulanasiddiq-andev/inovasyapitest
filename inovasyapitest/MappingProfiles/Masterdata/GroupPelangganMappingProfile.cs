using AutoMapper;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Models.Masterdata;

namespace inovasyapitest.MappingProfiles.Masterdata
{
    public class GroupPelangganMappingProfile : Profile
    {
        public GroupPelangganMappingProfile()
        {
			CreateMap<GroupPelangganModel, GroupPelangganDto>();
            CreateMap<GroupPelangganDto, GroupPelangganModel>();
            CreateMap<GroupPelangganModel, ValueDisplayDto>()
				.ForMember(
					dest => dest.Value,
					opt => opt.MapFrom(src => $"{src.GroupPelangganId}")
				)
				.ForMember(
					dest => dest.Display,
					opt => opt.MapFrom(src => $"{src.Nama}")
				);
		}
    }
}