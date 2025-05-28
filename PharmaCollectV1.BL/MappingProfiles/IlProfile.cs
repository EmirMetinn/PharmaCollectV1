using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class IlProfile : Profile
    {
        public IlProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<IlDTO, Il>().ReverseMap();
        }
    }
} 