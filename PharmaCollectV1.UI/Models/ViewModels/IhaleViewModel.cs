using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class IhaleViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hedef miktar zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Hedef miktar 1'den büyük olmalıdır")]
        [Display(Name = "Hedef Miktar")]
        public int HedefMiktar { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur")]
        [Display(Name = "Başlangıç Tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Required(ErrorMessage = "Kapanış tarihi zorunludur")]
        [Display(Name = "Kapanış Tarihi")]
        public DateTime KapanisTarihi { get; set; }

        [Required(ErrorMessage = "Bitiş tarihi zorunludur")]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime BitisTarihi { get; set; }

        [Required(ErrorMessage = "Ürün ihale fiyatı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ürün ihale fiyatı 0'dan büyük olmalıdır")]
        [Display(Name = "Ürün İhale Fiyatı")]
        public decimal UrunIhaleFiyati { get; set; }

        [Required(ErrorMessage = "Piyasa fiyatı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Piyasa fiyatı 0'dan büyük olmalıdır")]
        [Display(Name = "Piyasa Fiyatı")]
        public decimal PiyasaFiyati { get; set; }

        [Required(ErrorMessage = "Minimum katılım zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Minimum katılım 1'den büyük olmalıdır")]
        [Display(Name = "Minimum Katılım")]
        public int MinimumKatilim { get; set; }

        [Required(ErrorMessage = "Maksimum miktar zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Maksimum miktar 1'den büyük olmalıdır")]
        [Display(Name = "Maksimum miktar")]
        public int MaksimumMiktar { get; set; }

        [Required(ErrorMessage = "Ürün seçimi zorunludur")]
        [Display(Name = "Ürün")]
        public int UrunId { get; set; }

        [Required(ErrorMessage = "Tedarikçi seçimi zorunludur")]
        [Display(Name = "Tedarikçi")]
        public int TedarikciId { get; set; }
        
        // İlişkili ürün ve tedarikçi bilgileri
        public string UrunAdi { get; set; }
        public string TedarikciAdi { get; set; }
        public string KullaniciAdi { get; set; }
        public bool AktifMi { get; set; }
        public int KatilimSayisi { get; set; }
        public int ToplananMiktar { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Urunler { get; set; }
        public List<SelectListItem> Tedarikciler { get; set; }
        public List<SelectListItem> Ilceler { get; set; }
    }
} 