using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    public class BakiyeIslemProfile : Profile
    {
        public BakiyeIslemProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<BakiyeIslemDTO, BakiyeIslem>()
                .ReverseMap()
                .ForMember(dest => dest.Eczane, opt => opt.MapFrom(src => src.Eczane))
                .ForMember(dest => dest.IslemTuru, opt => opt.MapFrom(src => src.IslemTuru))
                .ForMember(dest => dest.OdemeSekli, opt => opt.MapFrom(src => src.OdemeGecmisi != null ? src.OdemeGecmisi.OdemeSekli : null));
        }
    }
} 