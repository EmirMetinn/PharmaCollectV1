using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class SurucuViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Kullanıcı seçimi zorunludur")]
        [Display(Name = "Kullanıcı")]
        public int KullaniciId { get; set; }
        
        // İlişkili kullanıcı bilgisi
        public string KullaniciAdi { get; set; }
        public int TeslimatSayisi { get; set; }
        public int BolgeAtamaSayisi { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Kullanicilar { get; set; }
    }
} 