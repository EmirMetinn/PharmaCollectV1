using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class SurucuBolgeAtamaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sürücü seçimi zorunludur")]
        [Display(Name = "Sürücü")]
        public int SurucuId { get; set; }

        [Required(ErrorMessage = "İlçe seçimi zorunludur")]
        [Display(Name = "İlçe")]
        public int IlceId { get; set; }
        
        // İlişkili sürücü ve ilçe bilgileri
        public string SurucuAdSoyad { get; set; }
        public string IlceAdi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Suruculer { get; set; }
        public List<SelectListItem> Ilceler { get; set; }
    }
} 