using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class SatisIlanViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Birim fiyat zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Birim fiyat 0'dan büyük olmalıdır")]
        [Display(Name = "Birim Fiyat")]
        public decimal BirimFiyat { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar 1'den büyük olmalıdır")]
        [Display(Name = "Miktar")]
        public int Miktar { get; set; }

        [Required(ErrorMessage = "Son kullanma tarihi zorunludur")]
        [Display(Name = "Son Kullanma Tarihi")]
        public DateTime SonKullanmaTarihi { get; set; }

        [Required(ErrorMessage = "Yayın açılış tarihi zorunludur")]
        [Display(Name = "Yayın Açılış Tarihi")]
        public DateTime YayinAcilisTarihi { get; set; }

        [Required(ErrorMessage = "Ürün seçimi zorunludur")]
        [Display(Name = "Ürün")]
        public int UrunId { get; set; }

        [Required(ErrorMessage = "Eczane seçimi zorunludur")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }
        
        // İlişkili ürün ve eczane bilgileri
        public string UrunAdi { get; set; }
        public string EczaneAdi { get; set; }
        public string KategoriAdi { get; set; }
        public string MarkaAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Urunler { get; set; }
        public List<SelectListItem> Eczaneler { get; set; }
    }
} 