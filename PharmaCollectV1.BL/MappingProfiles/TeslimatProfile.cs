using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    public class TeslimatProfile : Profile
    {
        public TeslimatProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<TeslimatDTO, Teslimat>()
                .ReverseMap()
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.IhaleKatilim.Eczane.EczaneAdi))
                .ForMember(dest => dest.SurucuAdSoyad, opt => opt.MapFrom(src => src.Surucu.AdSoyad))
                .ForMember(dest => dest.Eczane, opt => opt.MapFrom(src => src.IhaleKatilim.Eczane))
                .ForMember(dest => dest.IhaleId, opt => opt.MapFrom(src => src.IhaleKatilim.IhaleId));
        }
    }
} 