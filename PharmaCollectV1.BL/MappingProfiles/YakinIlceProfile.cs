using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class YakinIlceProfile : Profile
    {
        public YakinIlceProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<YakinIlceDTO, YakinIlce>()
                .ReverseMap()
                .ForMember(dest => dest.IlceAdi, opt => opt.MapFrom(src => src.Ilce.Ad))
                .ForMember(dest => dest.YakinIlceAdi, opt => opt.MapFrom(src => src.Ilce.Ad));
        }
    }
} 