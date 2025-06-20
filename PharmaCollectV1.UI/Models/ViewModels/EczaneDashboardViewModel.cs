using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class EczaneDashboardViewModel
    {
        public string EczaneAdi { get; set; }
        public decimal Bakiye { get; set; }
        public int TicketAdet { get; set; }
        public int KatilabilecegiIhaleSayisi { get; set; }

        // Genişleme için: örneğin en son 5 ihale
        public List<IhaleDTO> SonIhaleler { get; set; }
    }
}
