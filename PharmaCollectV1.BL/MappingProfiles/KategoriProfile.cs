using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class KategoriProfile : Profile
    {
        public KategoriProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<KategoriDTO, Kategori>()
                .ReverseMap();
        }
    }
} 