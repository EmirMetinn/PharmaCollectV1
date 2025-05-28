using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class IhaleKatilimViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Talep miktarı zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Talep miktarı 1'den büyük olmalıdır")]
        [Display(Name = "Talep Miktarı")]
        public int TalepMiktar { get; set; }

        [Required(ErrorMessage = "Eczane seçimi zorunludur")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }

        [Required(ErrorMessage = "İhale seçimi zorunludur")]
        [Display(Name = "İhale")]
        public int IhaleId { get; set; }
        
        // İlişkili eczane ve ihale bilgileri
        public string EczaneAdi { get; set; }
        public string IhaleAdi { get; set; }
        public string UrunAdi { get; set; }
        public int TeslimatSayisi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Eczaneler { get; set; }
        public List<SelectListItem> Ihaleler { get; set; }
    }
} 