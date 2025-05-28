using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class TedarikciProfile : Profile
    {
        public TedarikciProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<TedarikciDTO, Tedarikci>()
                .ReverseMap();

        }
    }
} 