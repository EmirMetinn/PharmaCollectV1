using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class IhaleIlceViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İhale seçimi zorunludur")]
        [Display(Name = "İhale")]
        public int IhaleId { get; set; }

        [Required(ErrorMessage = "İlçe seçimi zorunludur")]
        [Display(Name = "İlçe")]
        public int IlceId { get; set; }
        
        // İlişkili ihale ve ilçe bilgileri
        public string IhaleAdi { get; set; }
        public string IlceAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Ihaleler { get; set; }
        public List<SelectListItem> Ilceler { get; set; }
    }
} 