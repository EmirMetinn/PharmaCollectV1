using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class IlViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İl adı zorunludur")]
        [Display(Name = "İl Adı")]
        public string Ad { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Ilceler { get; set; }
    }
} 