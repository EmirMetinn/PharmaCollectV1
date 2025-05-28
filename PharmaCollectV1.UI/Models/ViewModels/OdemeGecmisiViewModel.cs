using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class OdemeGecmisiViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tarih zorunludur")]
        [Display(Name = "Tarih")]
        public DateTime Tarih { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur")]
        [Range(0, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır")]
        [Display(Name = "Tutar")]
        public decimal Tutar { get; set; }

        [Required(ErrorMessage = "Ödeme şekli zorunludur")]
        [Display(Name = "Ödeme Şekli")]
        public string OdemeSekli { get; set; }

        [Required(ErrorMessage = "Durum zorunludur")]
        [Display(Name = "Durum")]
        public string Durum { get; set; }

        [Required(ErrorMessage = "İşlem kodu zorunludur")]
        [Display(Name = "İşlem Kodu")]
        public string IslemKod { get; set; }

        [Required(ErrorMessage = "Eczane seçimi zorunludur")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }
        
        // Navigation Property
        public EczaneViewModel Eczane { get; set; }
    }
} 