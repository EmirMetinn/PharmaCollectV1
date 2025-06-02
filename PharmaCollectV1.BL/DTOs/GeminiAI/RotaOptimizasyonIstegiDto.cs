namespace PharmaCollectV1.BL.DTOs.GeminiAI
{
    public class RotaOptimizasyonIstegiDto
    {
        public int IhaleId { get; set; }
        public string IhaleAdi { get; set; } = string.Empty;
        public string Bolge { get; set; } = string.Empty;
        public List<EczaneKonumDto> Eczaneler { get; set; } = new();
        public DateTime BaslangicZamani { get; set; }
        public bool TrafikDurumunuDikkateAl { get; set; } = true;
        public bool HavaDurumunuDikkateAl { get; set; } = true;
        public bool YakitOptimizasyonu { get; set; } = true;
    }

    public class EczaneKonumDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public string Durum { get; set; } = "Bekliyor"; // Bekliyor, Tamamlandı
        public int OncelikSirasi { get; set; } = 0;
    }

    public class RotaOptimizasyonSonucuDto
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; } = string.Empty;
        public string TahminiMesafe { get; set; } = string.Empty;
        public string TahminiSure { get; set; } = string.Empty;
        public decimal YakitMaliyeti { get; set; }
        public decimal ZamanTasarrufu { get; set; } // Yüzde olarak
        public List<OptimizeEczaneDto> OptimizeEczaneler { get; set; } = new();
        public string AIAciklamasi { get; set; } = string.Empty;
        public DateTime EnIyiCikisZamani { get; set; }
    }

    public class OptimizeEczaneDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public int ZiyaretSirasi { get; set; }
        public DateTime TahminiVarisZamani { get; set; }
        public string TahminiBeklemesSuresi { get; set; } = string.Empty;
        public string Notlar { get; set; } = string.Empty;
    }

    public class TrafikAnalizSonucuDto
    {
        public string Bolge { get; set; } = string.Empty;
        public string TrafikYogunlugu { get; set; } = string.Empty; // Düşük, Normal, Yoğun, Çok Yoğun
        public List<string> AlternatifRotalar { get; set; } = new();
        public string Oneriler { get; set; } = string.Empty;
        public DateTime AnalizZamani { get; set; }
    }

    public class EczaneZiyaretSirasiDto
    {
        public List<OptimizeEczaneDto> SiraliEczaneler { get; set; } = new();
        public string OptimizasyonNedeni { get; set; } = string.Empty;
        public decimal TasarrufOrani { get; set; }
    }

    public class EnIyiCikisZamaniDto
    {
        public DateTime OnerileZaman { get; set; }
        public string Neden { get; set; } = string.Empty;
        public TrafikAnalizSonucuDto TrafikAnalizi { get; set; } = new();
        public string HavaDurumu { get; set; } = string.Empty;
    }
} 