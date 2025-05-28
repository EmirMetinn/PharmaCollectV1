using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class KullaniciProfile : Profile
    {
        public KullaniciProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<KullaniciDTO, Kullanici>()
                .ReverseMap()
                .ForMember(dest => dest.RolAdi, opt => opt.MapFrom(src => src.Rol.KullaniciRolu))
                .ForMember(dest => dest.EczaneSayisi, opt => opt.MapFrom(src => src.Eczaneler.Count))
                .ForMember(dest => dest.SurucuSayisi, opt => opt.MapFrom(src => src.Suruculer.Count));
        }
    }
} 