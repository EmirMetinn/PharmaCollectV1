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
                .ForMember(dest => dest.UyelikTipi, opt => opt.MapFrom(src => src.UyelikTipi))
                .ForMember(dest => dest.PremiumBaslangic, opt => opt.MapFrom(src => src.PremiumBaslangic))
                .ForMember(dest => dest.PremiumBitis, opt => opt.MapFrom(src => src.PremiumBitis))
                .ReverseMap()
                .ForMember(dest => dest.IlceAdi, opt => opt.MapFrom(src => src.Ilce.Ad))
                .ForMember(dest => dest.IlAdi, opt => opt.MapFrom(src => src.Ilce.Il.Ad))
                .ForMember(dest => dest.UyelikTipi, opt => opt.MapFrom(src => src.UyelikTipi))
                .ForMember(dest => dest.PremiumBaslangic, opt => opt.MapFrom(src => src.PremiumBaslangic))
                .ForMember(dest => dest.PremiumBitis, opt => opt.MapFrom(src => src.PremiumBitis))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate));
        }
    }
}