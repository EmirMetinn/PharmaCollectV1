using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    public class EczaneProfile : Profile
    {
        public EczaneProfile()
        {
            // DTO to Entity mapping (two-way)
            CreateMap<EczaneDTO, Eczane>()
                .ReverseMap()
                .ForMember(dest => dest.IlceAdi, opt => opt.MapFrom(src => src.Ilce != null ? src.Ilce.Ad : ""))
                .ForMember(dest => dest.IlAdi, opt => opt.MapFrom(src => src.Ilce != null && src.Ilce.Il != null ? src.Ilce.Il.Ad : ""))
                .ForMember(dest => dest.KullaniciId, opt => opt.MapFrom(src => src.KullaniciId));
        }
    }
}