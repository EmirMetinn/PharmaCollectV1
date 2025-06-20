using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class EczaneDetayViewModel
    {
        public EczaneDTO Eczane { get; set; } = new();
        public List<BakiyeIslemDTO> BakiyeIslemleri { get; set; } = new();
        public List<OdemeGecmisiDTO> OdemeGecmisi { get; set; } = new();
        public List<IhaleKatilimDTO> IhaleKatilimlari { get; set; } = new();
        
        // Eczane bilgileri için kısayol property'ler
        public int Id => Eczane.Id;
        public string EczaneAdi => Eczane.EczaneAdi;
        public string SahipAdSoyad => Eczane.SahipAdSoyad;
        public string Telefon => Eczane.Telefon;
        public string Adres => Eczane.Adres;
        public string IlceAdi => Eczane.IlceAdi;
        public string IlAdi => Eczane.IlAdi;
        public bool OnaylandiMi => Eczane.OnaylandiMi;
        public decimal Bakiye => Eczane.Bakiye;
        public int TicketAdet => Eczane.TicketAdet;
        
        // İstatistikler
        public decimal ToplamBakiye => BakiyeIslemleri.Sum(b => b.Tutar);
        public decimal ToplamOdeme => OdemeGecmisi.Sum(o => o.Tutar);
        public int ToplamIhaleKatilimi => IhaleKatilimlari.Count();
        public int KazanilanIhale => IhaleKatilimlari.Count(); // Şimdilik tüm katılımlar
    }
} 