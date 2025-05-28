using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class SatisIlanProfile : Profile
    {
        public SatisIlanProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<SatisIlanDTO, SatisIlan>()
                .ReverseMap()
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.Eczane.EczaneAdi))
                .ForMember(dest => dest.UrunAdi, opt => opt.MapFrom(src => src.Urun.Ad))
                .ForMember(dest => dest.KategoriAdi, opt => opt.MapFrom(src => src.Urun.Kategori.Ad))
                .ForMember(dest => dest.MarkaAdi, opt => opt.MapFrom(src => src.Urun.Marka.Ad));
        }
    }
}