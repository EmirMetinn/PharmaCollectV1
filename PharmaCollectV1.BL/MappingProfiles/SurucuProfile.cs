using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class SurucuProfile : Profile
    {
        public SurucuProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<SurucuDTO, Surucu>()
                .ReverseMap()
                .ForMember(dest => dest.EPosta, opt => opt.MapFrom(src => src.Kullanici.EPosta));
        }
    }
} 