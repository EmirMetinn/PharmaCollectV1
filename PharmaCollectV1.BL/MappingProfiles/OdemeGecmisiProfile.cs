using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    public class OdemeGecmisiProfile : Profile
    {
        public OdemeGecmisiProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<OdemeGecmisiDTO, OdemeGecmisi>()
                .ReverseMap()
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.Eczane.EczaneAdi))
                .ForMember(dest => dest.IslemTarihi, opt => opt.MapFrom(src => src.Tarih));
        }
    }
} 