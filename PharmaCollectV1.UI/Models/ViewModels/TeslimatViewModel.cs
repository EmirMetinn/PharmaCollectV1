using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class TeslimatViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Teslim Edildi Mi")]
        public bool TeslimEdildiMi { get; set; }

        [Required(ErrorMessage = "Teslimat tarihi zorunludur")]
        [Display(Name = "Teslimat Tarihi")]
        public DateTime TeslimatTarihi { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime OlusturulmaTarihi { get; set; }

        [Required(ErrorMessage = "Durum seçimi zorunludur")]
        [Display(Name = "Durum")]
        public TeslimatDurum Durum { get; set; }

        [Required(ErrorMessage = "İhale katılım seçimi zorunludur")]
        [Display(Name = "İhale Katılım")]
        public int IhaleKatilimId { get; set; }

        [Required(ErrorMessage = "Sürücü seçimi zorunludur")]
        [Display(Name = "Sürücü")]
        public int SurucuId { get; set; }
        
        // İlişkili ihale katılım ve sürücü bilgileri
        public string IhaleAdi { get; set; }
        public string EczaneAdi { get; set; }
        public string SurucuAdSoyad { get; set; }
        public string DurumAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> IhaleKatilimlar { get; set; }
        public List<SelectListItem> Suruculer { get; set; }
        public List<SelectListItem> Durumlar { get; set; }
    }
} 