using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class MarkaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Marka adı zorunludur")]
        [Display(Name = "Marka Adı")]
        public string Ad { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Urunler { get; set; }
    }
} 