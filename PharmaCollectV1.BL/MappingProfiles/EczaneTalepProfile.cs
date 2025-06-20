using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    public class EczaneTalepProfile : Profile
    {
        public EczaneTalepProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<EczaneTalepDTO, EczaneTalep>()
                .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama))
                .ForMember(dest => dest.Durum, opt => opt.MapFrom(src => src.Durum))
                .ReverseMap()
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.Eczane.EczaneAdi))
                .ForMember(dest => dest.UrunAdi, opt => opt.MapFrom(src => src.Urun.Ad))
                .ForMember(dest => dest.TalepTarihi, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""))
                .ForMember(dest => dest.Durum, opt => opt.MapFrom(src => src.Durum ?? "Beklemede"));
        }
    }
} 