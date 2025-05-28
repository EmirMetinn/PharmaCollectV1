using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class IlceViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlçe adı zorunludur")]
        [Display(Name = "İlçe Adı")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "İl seçimi zorunludur")]
        [Display(Name = "İl")]
        public int IlId { get; set; }
        
        // İlişkili il bilgisi
        public string IlAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Iller { get; set; }
    }
} 