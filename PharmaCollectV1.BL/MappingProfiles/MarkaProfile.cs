using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class MarkaProfile : Profile
    {
        public MarkaProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<MarkaDTO, Marka>()
                .ReverseMap();
        }
    }
} 