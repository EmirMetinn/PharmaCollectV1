using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Eczane Adı")]
        public string EczaneAdi { get; set; }

        [Display(Name = "Eczane Sahibi")]
        public string SahipAdSoyad { get; set; }

        [Display(Name = "Adres")]
        public string Adres { get; set; }

        [Display(Name = "Telefon")]
        public string Telefon { get; set; }

        [Display(Name = "Ticket Adedi")]
        public int TicketAdet { get; set; }

        [Display(Name = "Bakiye")]
        public decimal Bakiye { get; set; }

        [Display(Name = "İlçe")]
        public string IlceAdi { get; set; }

        // Profile specific properties
        [Display(Name = "Üyelik Tarihi")]
        public DateTime UyelikTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Son Giriş")]
        public DateTime? SonGiris { get; set; }

        [Display(Name = "Premium Üyelik")]
        public bool PremiumAktifMi { get; set; }

        [Display(Name = "Premium Başlangıç")]
        public DateTime? PremiumBaslangic { get; set; }

        [Display(Name = "Premium Bitiş")]
        public DateTime? PremiumBitis { get; set; }

        // Calculated properties
        public int PremiumKalanGun => PremiumAktifMi && PremiumBitis.HasValue 
            ? Math.Max(0, (PremiumBitis.Value - DateTime.Now).Days)
            : 0;

        public string HesapDurumu => PremiumAktifMi ? "Premium" : "Standart";
    }
} 