using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class SatinAlimGecmisiViewModel
    {
        public SatinAlimGecmisiViewModel()
        {
            SatinAlimlar = new List<OdemeGecmisiDTO>();
        }

        public List<OdemeGecmisiDTO> SatinAlimlar { get; set; }
        public decimal ToplamHarcama { get; set; }
        public int EczaneId { get; set; }
    }
} 