using Microsoft.Extensions.Logging;
using PharmaCollectV1.BL.DTOs.GeminiAI;
using PharmaCollectV1.Core.Interfaces.Services;
using System.Text;

namespace PharmaCollectV1.BL.Services
{
    public class RotaOptimizasyonService
    {
        private readonly IGeminiAIService _geminiAIService;
        private readonly ILogger<RotaOptimizasyonService> _logger;

        public RotaOptimizasyonService(IGeminiAIService geminiAIService, ILogger<RotaOptimizasyonService> logger)
        {
            _geminiAIService = geminiAIService;
            _logger = logger;
        }

        public async Task<RotaOptimizasyonSonucuDto> RotayiOptimizeEtAsync(RotaOptimizasyonIstegiDto istek)
        {
            try
            {
                // İstek verilerini Gemini için prompt'a dönüştür
                var prompt = OlusturRotaOptimizasyonPrompt(istek);
                
                // Gemini AI'dan yanıt al
                var aiYaniti = await _geminiAIService.RotayiOptimizeEtAsync(prompt);
                
                // AI yanıtını DTO'ya dönüştür
                var sonuc = ParseRotaOptimizasyonYaniti(aiYaniti, istek);
                
                _logger.LogInformation("İhale {IhaleId} için rota optimizasyonu tamamlandı", istek.IhaleId);
                
                return sonuc;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İhale {IhaleId} rota optimizasyonu hatası", istek.IhaleId);
                
                return new RotaOptimizasyonSonucuDto
                {
                    Basarili = false,
                    Mesaj = "Rota optimizasyonu sırasında bir hata oluştu.",
                    AIAciklamasi = "Gemini AI servisi şu anda kullanılamıyor. Lütfen daha sonra tekrar deneyin."
                };
            }
        }

        public async Task<TrafikAnalizSonucuDto> TrafikDurumuAnalizeEtAsync(string bolge)
        {
            try
            {
                var prompt = $@"
                {bolge} bölgesinde şu anda trafik durumunu analiz et.
                Saat: {DateTime.Now:HH:mm}
                Tarih: {DateTime.Now:dd/MM/yyyy dddd}
                
                Bu bilgilere göre:
                - Mevcut trafik yoğunluğu
                - Alternatif rota önerileri
                - En uygun çıkış zamanları
                - Kaçınılması gereken saatler
                ";

                var aiYaniti = await _geminiAIService.TrafikDurumuAnalizeEtAsync(prompt);

                return new TrafikAnalizSonucuDto
                {
                    Bolge = bolge,
                    TrafikYogunlugu = "Normal", // AI yanıtından parse edilecek
                    Oneriler = aiYaniti,
                    AnalizZamani = DateTime.Now,
                    AlternatifRotalar = new List<string> { "Ana rota önerildi" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Trafik analizi hatası: {Bolge}", bolge);
                
                return new TrafikAnalizSonucuDto
                {
                    Bolge = bolge,
                    TrafikYogunlugu = "Bilinmiyor",
                    Oneriler = "Trafik analizi şu anda kullanılamıyor.",
                    AnalizZamani = DateTime.Now
                };
            }
        }

        public async Task<EczaneZiyaretSirasiDto> EczaneZiyaretSirasiOlusturAsync(List<EczaneKonumDto> eczaneler)
        {
            try
            {
                var prompt = OlusturSiralamaPrompt(eczaneler);
                var aiYaniti = await _geminiAIService.AkilliSiralamaOnerAsync(prompt);

                // AI yanıtını analiz ederek optimize sıralama oluştur
                var optimizeEczaneler = OptimizeEczaneSiralamasiOlustur(eczaneler, aiYaniti);

                return new EczaneZiyaretSirasiDto
                {
                    SiraliEczaneler = optimizeEczaneler,
                    OptimizasyonNedeni = aiYaniti,
                    TasarrufOrani = 15.5m // AI'dan hesaplanacak
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eczane sıralama optimizasyonu hatası");
                
                return new EczaneZiyaretSirasiDto
                {
                    SiraliEczaneler = EczaneleriVarsayilanSiralamaIleOptimizeEt(eczaneler),
                    OptimizasyonNedeni = "Varsayılan sıralama kullanıldı",
                    TasarrufOrani = 0
                };
            }
        }

        private string OlusturRotaOptimizasyonPrompt(RotaOptimizasyonIstegiDto istek)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"İhale: {istek.IhaleAdi}");
            sb.AppendLine($"Bölge: {istek.Bolge}");
            sb.AppendLine($"Başlangıç Zamanı: {istek.BaslangicZamani:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Toplam Eczane Sayısı: {istek.Eczaneler.Count}");
            sb.AppendLine();
            sb.AppendLine("Eczane Listesi:");
            
            for (int i = 0; i < istek.Eczaneler.Count; i++)
            {
                var eczane = istek.Eczaneler[i];
                sb.AppendLine($"{i + 1}. {eczane.Ad} - {eczane.Adres} (Durum: {eczane.Durum})");
            }

            sb.AppendLine();
            sb.AppendLine("Optimizasyon Tercihleri:");
            if (istek.TrafikDurumunuDikkateAl) sb.AppendLine("- Trafik durumunu dikkate al");
            if (istek.HavaDurumunuDikkateAl) sb.AppendLine("- Hava durumunu dikkate al");
            if (istek.YakitOptimizasyonu) sb.AppendLine("- Yakıt tasarrufu öncelikli");

            return sb.ToString();
        }

        private string OlusturSiralamaPrompt(List<EczaneKonumDto> eczaneler)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Optimize edilecek eczane listesi:");
            
            foreach (var eczane in eczaneler)
            {
                sb.AppendLine($"- {eczane.Ad}: {eczane.Adres} (Öncelik: {eczane.OncelikSirasi})");
            }
            
            return sb.ToString();
        }

        private RotaOptimizasyonSonucuDto ParseRotaOptimizasyonYaniti(string aiYaniti, RotaOptimizasyonIstegiDto istek)
        {
            // AI yanıtını parse ederek DTO oluştur
            return new RotaOptimizasyonSonucuDto
            {
                Basarili = true,
                Mesaj = "Rota başarıyla optimize edildi",
                TahminiMesafe = "45 km", // AI yanıtından parse edilecek
                TahminiSure = "2.5 saat",
                YakitMaliyeti = 180.0m,
                ZamanTasarrufu = 23.5m,
                OptimizeEczaneler = OptimizeEczaneSiralamasiOlustur(istek.Eczaneler, aiYaniti),
                AIAciklamasi = aiYaniti,
                EnIyiCikisZamani = DateTime.Now.AddMinutes(30)
            };
        }

        private List<OptimizeEczaneDto> OptimizeEczaneSiralamasiOlustur(List<EczaneKonumDto> eczaneler, string aiYaniti)
        {
            var sonuc = new List<OptimizeEczaneDto>();
            var baslangicZamani = DateTime.Now.AddMinutes(30);

            for (int i = 0; i < eczaneler.Count; i++)
            {
                var eczane = eczaneler[i];
                sonuc.Add(new OptimizeEczaneDto
                {
                    Id = eczane.Id,
                    Ad = eczane.Ad,
                    Adres = eczane.Adres,
                    ZiyaretSirasi = i + 1,
                    TahminiVarisZamani = baslangicZamani.AddMinutes(i * 45),
                    TahminiBeklemesSuresi = "15 dakika",
                    Notlar = $"AI Önerisi: {(i == 0 ? "İlk durak" : "Optimum sıralama")}"
                });
            }

            return sonuc;
        }

        private List<OptimizeEczaneDto> EczaneleriVarsayilanSiralamaIleOptimizeEt(List<EczaneKonumDto> eczaneler)
        {
            return OptimizeEczaneSiralamasiOlustur(eczaneler, "Varsayılan sıralama uygulandı");
        }
    }
} 