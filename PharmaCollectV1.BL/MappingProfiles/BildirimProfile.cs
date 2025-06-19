using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.MappingProfiles
{
    public class BildirimProfile : Profile
    {
        public BildirimProfile()
        {
            CreateMap<Bildirim, BildirimDTO>().ReverseMap();
        }
    }
}
