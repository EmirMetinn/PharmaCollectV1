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
                .ForMember(dest => dest.KullaniciId, opt => opt.MapFrom(src => src.KullaniciId))
                .ForMember(dest => dest.OnaylandiMi, opt => opt.MapFrom(src => src.OnaylandiMi))
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => (decimal?)src.Latitude))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => (decimal?)src.Longitude))
                .ForMember(dest => dest.UyelikTipi, opt => opt.MapFrom(src => src.UyelikTipi))
                .ForMember(dest => dest.PremiumBaslangic, opt => opt.MapFrom(src => src.PremiumBaslangic))
                .ForMember(dest => dest.PremiumBitis, opt => opt.MapFrom(src => src.PremiumBitis))
                .ReverseMap()
                .ForMember(dest => dest.IlceAdi, opt => opt.MapFrom(src => src.Ilce.Ad))
                .ForMember(dest => dest.IlAdi, opt => opt.MapFrom(src => src.Ilce.Il.Ad))
                .ForMember(dest => dest.EPosta, opt => opt.MapFrom(src => src.Ilce.Il.Ad)) // Geçici olarak, gerçek EPosta field'ı entity'de yoksa
                .ForMember(dest => dest.KullaniciId, opt => opt.MapFrom(src => src.KullaniciId))
                .ForMember(dest => dest.OnaylandiMi, opt => opt.MapFrom(src => src.OnaylandiMi))
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => (double?)src.Latitude))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => (double?)src.Longitude))
                .ForMember(dest => dest.UyelikTipi, opt => opt.MapFrom(src => src.UyelikTipi))
                .ForMember(dest => dest.PremiumBaslangic, opt => opt.MapFrom(src => src.PremiumBaslangic))
                .ForMember(dest => dest.PremiumBitis, opt => opt.MapFrom(src => src.PremiumBitis))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate));
        }
    }
}