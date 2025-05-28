using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class EczaneTalepProfile : Profile
    {
        public EczaneTalepProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<EczaneTalepDTO, EczaneTalep>()
                .ReverseMap()
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.Eczane.EczaneAdi))
                .ForMember(dest => dest.UrunAdi, opt => opt.MapFrom(src => src.Urun.Ad));
        }
    }
} 