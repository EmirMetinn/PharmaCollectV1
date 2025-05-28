using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class BakiyeIslemViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur")]
        [Range(0, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır")]
        [Display(Name = "Tutar")]
        public decimal Tutar { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }

        [Display(Name = "Ödeme Geçmişi")]
        public int? OdemeGecmisiId { get; set; }

        [Required(ErrorMessage = "Eczane seçimi zorunludur")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }

        [Required(ErrorMessage = "İşlem türü seçimi zorunludur")]
        [Display(Name = "İşlem Türü")]
        public int IslemTuruId { get; set; }

        [Display(Name = "Islem Tarihi")]
        public DateTime IslemTarihi { get; set; }
        
        // İlişkili bilgiler
        public string OdemeGecmisiAciklama { get; set; }
        public string EczaneAdi { get; set; }
        public string IslemTuruAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> OdemeGecmisleri { get; set; }
        public List<SelectListItem> Eczaneler { get; set; }
        public List<SelectListItem> IslemTurleri { get; set; }
    }
} 