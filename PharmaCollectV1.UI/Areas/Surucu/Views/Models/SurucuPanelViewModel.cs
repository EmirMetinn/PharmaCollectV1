using PharmaCollectV1.BL.DTOs;
using System.Collections.Generic;

namespace PharmaCollectV1.UI.Areas.Surucu.Views.Models
{
    internal class SurucuPanelViewModel
    {
        public SurucuDTO Surucu { get; set; }
        public List<TeslimatDTO> Teslimatlar { get; set; }
        public List<IhaleDTO> Ihaleler { get; set; }
    }
} 