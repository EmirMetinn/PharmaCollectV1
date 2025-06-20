using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Genel İstatistikler
        public int ToplamEczane { get; set; }
        public int OnayBekleyenEczane { get; set; }
        public int OnayliEczane { get; set; }
        public int ToplamSurucu { get; set; }
        public int AktifSurucu { get; set; }
        public int ToplamTedarikci { get; set; }
        public int AktifTedarikci { get; set; }
        public int ToplamUrun { get; set; }
        public int ToplamMarka { get; set; }
        public int ToplamKategori { get; set; }
        public int ToplamSatisIlani { get; set; }
        public int AktifSatisIlani { get; set; }
        public int AktifIhale { get; set; }
        public int TamamlananIhale { get; set; }
        public int BekleyenTeslimat { get; set; }
        public int TamamlananTeslimat { get; set; }

        // Listeleme Verileri
        public List<EczaneDTO> SonEczaneBasvurulari { get; set; } = new();
        public List<SatisIlanDTO> SonSatisIlanlari { get; set; } = new();
        public List<SurucuDTO> SonEklenenSuruculer { get; set; } = new();
        public List<TedarikciDTO> SonEklenenTedarikci { get; set; } = new();
        public List<IhaleDTO> SonIhaleler { get; set; } = new();
        public List<TeslimatDTO> SonTeslimatlar { get; set; } = new();

        // Aylık Veriler (Grafik için)
        public Dictionary<string, int> AylikEczaneBasvurulari { get; set; } = new();
        public Dictionary<string, int> AylikSatisIlanlari { get; set; } = new();
        public Dictionary<string, int> AylikIhaleler { get; set; } = new();
    }
} 