using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class YakinIlceViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlçe seçimi zorunludur")]
        [Display(Name = "İlçe")]
        public int IlceId { get; set; }

        [Required(ErrorMessage = "Yakın ilçe seçimi zorunludur")]
        [Display(Name = "Yakın İlçe")]
        public int YakinIlceId { get; set; }
        
        // İlişkili ilçe bilgileri
        public string IlceAdi { get; set; }
        public string YakinIlceAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Ilceler { get; set; }
        public List<SelectListItem> YakinIlceler { get; set; }
    }
} 