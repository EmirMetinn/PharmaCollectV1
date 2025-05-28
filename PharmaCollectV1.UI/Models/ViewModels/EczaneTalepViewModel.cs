using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class EczaneTalepViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Onaylandı Mı")]
        public bool OnaylandiMi { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar 1'den büyük olmalıdır")]
        [Display(Name = "Miktar")]
        public int Miktar { get; set; }

        [Required(ErrorMessage = "Eczane seçimi zorunludur")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }

        [Required(ErrorMessage = "Ürün seçimi zorunludur")]
        [Display(Name = "Ürün")]
        public int UrunId { get; set; }
        
        // İlişkili eczane ve ürün bilgileri
        public string EczaneAdi { get; set; }
        public string UrunAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Eczaneler { get; set; }
        public List<SelectListItem> Urunler { get; set; }
    }
} 