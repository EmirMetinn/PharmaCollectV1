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
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.Eczane.EczaneAdi))
                .ForMember(dest => dest.IslemTuruAdi, opt => opt.MapFrom(src => src.IslemTuru.IslemAdi))
                .ForMember(dest => dest.OdemeSekli, opt => opt.MapFrom(src => src.OdemeGecmisi != null ? src.OdemeGecmisi.OdemeSekli : null))
                .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Tutar))
                .ForMember(dest => dest.IslemTuru, opt => opt.MapFrom(src => src.IslemTuru != null ? src.IslemTuru.IslemAdi : ""));
        }
    }
} 