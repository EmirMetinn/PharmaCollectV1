using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;
namespace PharmaCollectV1.BL.MappingProfiles
{
    internal class UrunProfile : Profile
    {
        public UrunProfile()
        {

            // DTO to Entity mapping (two-way)
            CreateMap<UrunDTO, Urun>()
                .ReverseMap()
                .ForMember(dest => dest.KategoriAdi, opt => opt.MapFrom(src => src.Kategori.Ad))
                .ForMember(dest => dest.MarkaAdi, opt => opt.MapFrom(src => src.Marka.Ad));
        }
    }
}