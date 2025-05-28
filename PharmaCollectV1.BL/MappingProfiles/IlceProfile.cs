using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class IlceProfile : Profile
    {
        public IlceProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<IlceDTO, Ilce>()
                .ReverseMap()
                .ForMember(dest => dest.IlAdi, opt => opt.MapFrom(src => src.Il.Ad))
                .ForMember(dest => dest.EczaneSayisi, opt => opt.MapFrom(src => src.Eczaneler.Count));

        }
    }
} 