using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class EczaneProfilViewModel
    {
        [Display(Name = "Eczane Adı")]
        public string EczaneAdi { get; set; }

        [Display(Name = "Adres")]
        public string Adres { get; set; }

        [Display(Name = "Telefon")]
        public string Telefon { get; set; }

        [Display(Name = "İlçe")]
        public string IlceAdi { get; set; }

        [Display(Name = "Ticket Sayısı")]
        public int TicketAdet { get; set; }

        [Display(Name = "Premium Üyelik")]
        public bool IsPremium { get; set; }

        [Display(Name = "Premium Başlangıç")]
        public DateTime? PremiumBaslangic { get; set; }

        [Display(Name = "Premium Bitiş")]
        public DateTime? PremiumBitis { get; set; }

        [Display(Name = "Sahip Ad Soyad")]
        public string SahipAdSoyad { get; set; }

        [Display(Name = "Bakiye")]
        public decimal Bakiye { get; set; }

        [Display(Name = "İl")]
        public string IlAdi { get; set; }

        // Premium durumu hesaplama
        public bool PremiumAktifMi 
        { 
            get 
            {
                if (!IsPremium || !PremiumBaslangic.HasValue || !PremiumBitis.HasValue)
                    return false;
                
                var now = DateTime.Now;
                return now >= PremiumBaslangic.Value && now <= PremiumBitis.Value;
            }
        }

        // Premium kalan gün sayısı
        public int PremiumKalanGun
        {
            get
            {
                if (!PremiumAktifMi)
                    return 0;
                
                var kalanGun = (PremiumBitis.Value - DateTime.Now).Days;
                return kalanGun > 0 ? kalanGun : 0;
            }
        }
    }
} 