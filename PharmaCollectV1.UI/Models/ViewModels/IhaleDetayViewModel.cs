using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class IhaleDetayViewModel
    {
        public IhaleDTO Ihale { get; set; }
        public List<IhaleKatilimDTO> Katilimlar { get; set; }
        public int EczaneId { get; set; }
        public bool TicketYeterliMi { get; set; }
        public bool KatildiMi { get; set; }
        public decimal BeklenenKar { get; set; }
        public IhaleKatilimDTO? KullaniciKatilimi { get; set; }
        public decimal? KarOrani { get; set; }
        public string IhaleDurumu { get; set; }
    }
}
