using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class TalepViewModel
    {
        public TalepViewModel()
        {
            Talepler = new List<EczaneTalepDTO>();
            Urunler = new List<SelectListItem>();
            YeniTalep = new EczaneTalepDTO();
        }

        public List<EczaneTalepDTO> Talepler { get; set; }
        public List<SelectListItem> Urunler { get; set; }
        public EczaneTalepDTO YeniTalep { get; set; }
        public int EczaneId { get; set; }
    }
} 