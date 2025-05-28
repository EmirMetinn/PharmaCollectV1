using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class SurucuBolgeAtamaProfile : Profile
    {
        public SurucuBolgeAtamaProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<SurucuBolgeAtamaDTO, SurucuBolgeAtama>()
                .ReverseMap()
                .ForMember(dest => dest.SurucuAdSoyad, opt => opt.MapFrom(src => src.Surucu.AdSoyad))
                .ForMember(dest => dest.IlceAdi, opt => opt.MapFrom(src => src.Ilce.Ad))
                .ForMember(dest => dest.IlAdi, opt => opt.MapFrom(src => src.Ilce.Il.Ad));
        }
    }
} 