using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class UrunViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur")]
        [Display(Name = "Ürün Adı")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Piyasa fiyatı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Piyasa fiyatı 0'dan büyük olmalıdır")]
        [Display(Name = "Piyasa Fiyatı")]
        public decimal PiyasaFiyati { get; set; }

        [Display(Name = "Ürün Resmi")]
        public string? UrunResim { get; set; }

        [Required(ErrorMessage = "Marka seçimi zorunludur")]
        [Display(Name = "Marka")]
        public int MarkaId { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur")]
        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }
        
        // İlişkili marka ve kategori bilgileri (sadece görüntüleme için)
        public string? MarkaAdi { get; set; }
        public string? KategoriAdi { get; set; }
        public int StokMiktari { get; set; }
        public int SatisIlanSayisi { get; set; }
        public int IhaleSayisi { get; set; }
        
        // Dropdown listeler (sadece form için)
        public List<SelectListItem>? Markalar { get; set; }
        public List<SelectListItem>? Kategoriler { get; set; }
    }
} 