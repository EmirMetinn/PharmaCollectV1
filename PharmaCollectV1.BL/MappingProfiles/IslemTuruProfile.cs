using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class IslemTuruProfile : Profile
    {
        public IslemTuruProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<IslemTuruDTO, IslemTuru>().ReverseMap();
        }
    }
} 