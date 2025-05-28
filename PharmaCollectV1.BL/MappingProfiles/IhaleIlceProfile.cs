using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class IhaleIlceProfile : Profile
    {
        public IhaleIlceProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<IhaleIlceDTO, IhaleIlce>()
                .ReverseMap()
                .ForMember(dest => dest.IlceAdi, opt => opt.MapFrom(src => src.Ilce.Ad));
        }
    }
} 