using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class TicketSatinAlViewModel
    {
        [Required(ErrorMessage = "Ticket sayısı zorunludur")]
        [Range(1, 100, ErrorMessage = "Ticket sayısı 1 ile 100 arasında olmalıdır")]
        [Display(Name = "Satın Alınacak Ticket Sayısı")]
        public int TicketSayisi { get; set; }

        [Display(Name = "Ticket Birim Fiyatı")]
        public decimal TicketFiyati { get; set; } = 10.00m; // Sabit fiyat: 1 Ticket = 10 ₺

        [Display(Name = "Toplam Tutar")]
        public decimal ToplamTutar => TicketSayisi * TicketFiyati;

        [Display(Name = "Mevcut Bakiye")]
        public decimal MevcutBakiye { get; set; }

        [Display(Name = "İşlem Sonrası Bakiye")]
        public decimal IslemSonrasiBakiye => MevcutBakiye - ToplamTutar;

        [Display(Name = "Mevcut Ticket Sayısı")]
        public int MevcutTicketSayisi { get; set; }

        [Display(Name = "İşlem Sonrası Ticket Sayısı")]
        public int IslemSonrasiTicketSayisi => MevcutTicketSayisi + TicketSayisi;

        [Display(Name = "Eczane Adı")]
        public string EczaneAdi { get; set; }

        public int EczaneId { get; set; }

        // Bakiye yeterli mi kontrol et
        public bool BakiyeYeterliMi => MevcutBakiye >= ToplamTutar;

        // Hızlı seçim için önceden tanımlanmış ticket paketleri
        public int[] HizliTicketPaketleri { get; set; } = { 1, 5, 10, 25, 50, 100 };

        // Ticket avantajları (bilgilendirme için)
        public Dictionary<string, string> TicketAvantajlari { get; set; } = new Dictionary<string, string>
        {
            { "İhale Katılımı", "Her ihaleye katılım için 1 ticket gereklidir" },
            { "Premium Özellikler", "Gelişmiş filtreleme ve arama özellikleri" },
            { "Öncelikli Destek", "7/24 öncelikli müşteri desteği" },
            { "Özel İndirimler", "Toplu alımlarda özel indirim fırsatları" }
        };
    }
} 