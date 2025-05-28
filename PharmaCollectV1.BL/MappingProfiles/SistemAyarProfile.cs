using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class SistemAyarProfile : Profile
    {
        public SistemAyarProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<SistemAyarDTO, SistemAyar>().ReverseMap();
        }
    }
} 