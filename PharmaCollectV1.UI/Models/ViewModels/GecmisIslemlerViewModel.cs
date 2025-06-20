using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class GecmisIslemlerViewModel
    {
        public GecmisIslemlerViewModel()
        {
            BakiyeIslemleri = new List<BakiyeIslemDTO>();
            OdemeGecmisi = new List<OdemeGecmisiDTO>();
        }

        public List<BakiyeIslemDTO> BakiyeIslemleri { get; set; }
        public List<OdemeGecmisiDTO> OdemeGecmisi { get; set; }
        public int EczaneId { get; set; }
        public decimal ToplamBakiye { get; set; }
        public decimal ToplamHarcama { get; set; }
    }
} 