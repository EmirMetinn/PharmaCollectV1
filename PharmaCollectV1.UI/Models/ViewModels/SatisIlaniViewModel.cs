using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class SatisIlaniViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün seçimi zorunludur")]
        [Display(Name = "Ürün")]
        public int UrunId { get; set; }

        [Display(Name = "Ürün Adı")]
        public string UrunAdi { get; set; }

        [Required(ErrorMessage = "Minimum miktar zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Minimum miktar 1'den büyük olmalıdır")]
        [Display(Name = "Minimum Satış Miktarı")]
        public int MinimumMiktar { get; set; }

        [Required(ErrorMessage = "Satış fiyatı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Satış fiyatı 0'dan büyük olmalıdır")]
        [Display(Name = "Satış Fiyatı")]
        public decimal Fiyat { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string Aciklama { get; set; }

        // Dropdown için
        public List<SelectListItem> Urunler { get; set; } = new List<SelectListItem>();

        // Ek bilgiler (View için)
        public string KategoriAdi { get; set; }
        public string MarkaAdi { get; set; }
        public DateTime YayinTarihi { get; set; }
        public bool AktifMi { get; set; }
    }
} 