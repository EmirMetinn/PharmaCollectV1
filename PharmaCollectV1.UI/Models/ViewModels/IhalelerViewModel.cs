using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class IhalelerViewModel
    {
        public IhalelerViewModel()
        {
            KatilabilecegiIhaleler = new List<IhaleDTO>();
            KatildigiIhaleler = new List<IhaleKatilimDTO>();
        }

        public List<IhaleDTO> KatilabilecegiIhaleler { get; set; }
        public List<IhaleKatilimDTO> KatildigiIhaleler { get; set; }
        public int EczaneId { get; set; }
    }
} 