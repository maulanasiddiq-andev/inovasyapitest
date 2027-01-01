using AutoMapper;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Models.Masterdata;

namespace inovasyapitest.MappingProfiles.Masterdata
{
    public class WilayahMappingProfile : Profile
    {
        public WilayahMappingProfile()
        {
            CreateMap<WilayahModel, WilayahDto>();
			CreateMap<WilayahDto, WilayahModel>();
        }
    }
}