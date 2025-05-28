using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class PremiumUyelikProfile : Profile
    {
        public PremiumUyelikProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<PremiumUyelikDTO, PremiumUyelik>()
                .ReverseMap()
                .ForMember(dest => dest.EczaneAdi, opt => opt.MapFrom(src => src.Eczane.EczaneAdi));
        }
    }
} 