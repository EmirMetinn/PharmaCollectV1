using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class KategoriViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur")]
        [Display(Name = "Kategori Adı")]
        public string Ad { get; set; }
        
        // Dropdown listeler (sadece form için)
        public List<SelectListItem>? Urunler { get; set; }
    }
} 