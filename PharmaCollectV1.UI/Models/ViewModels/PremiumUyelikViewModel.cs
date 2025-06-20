using System;
using System.ComponentModel.DataAnnotations;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class PremiumUyelikViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur")]
        [Display(Name = "Başlangıç Tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Required(ErrorMessage = "Bitiş tarihi zorunludur")]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime BitisTarihi { get; set; }

        [Required(ErrorMessage = "Eczane seçimi zorunludur")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }

        [Display(Name = "Aktif Mi")]
        public bool AktifMi { get; set; }
        
        // Premium specific properties
        public PremiumUyelikDTO? MevcutUyelik { get; set; }
        public decimal MevcutBakiye { get; set; }
        
        // Navigation Property
        public EczaneViewModel Eczane { get; set; }
    }
} 