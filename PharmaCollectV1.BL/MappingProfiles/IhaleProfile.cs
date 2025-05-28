using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;
using System.Linq;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class IhaleProfile : Profile
    {
        public IhaleProfile()
        {
            CreateMap<IhaleDTO, Ihale>()
                .ReverseMap()
                .ForMember(dest => dest.UrunAdi, opt => opt.MapFrom(src => src.Urun.Ad))
                .ForMember(dest => dest.TedarikciAdi, opt => opt.MapFrom(src => src.Tedarikci.Ad))
                .ForMember(dest => dest.KatilimciEczaneler, opt => opt.MapFrom(src => src.Katilimlar.Select(k => k.Eczane.EczaneAdi).ToList()))
                .ForMember(dest => dest.IhaleIlceler, opt => opt.MapFrom(src => src.IhaleIlceler.Select(i => i.Ilce.Ad).ToList()));
        }
    }
} 