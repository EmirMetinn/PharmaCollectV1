using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class EczaneViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Eczane adı zorunludur")]
        [Display(Name = "Eczane Adı")]
        public string EczaneAdi { get; set; }

        [Required(ErrorMessage = "Eczane sahibi adı soyadı zorunludur")]
        [Display(Name = "Eczane Sahibi")]
        public string SahipAdSoyad { get; set; }

        [Required(ErrorMessage = "Adres zorunludur")]
        [Display(Name = "Adres")]
        public string Adres { get; set; }

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Ticket adedi zorunludur")]
        [Range(0, int.MaxValue, ErrorMessage = "Ticket adedi 0'dan büyük olmalıdır")]
        [Display(Name = "Ticket Adedi")]
        public int TicketAdet { get; set; }

        [Required(ErrorMessage = "Bakiye zorunludur")]
        [Range(0, double.MaxValue, ErrorMessage = "Bakiye 0'dan büyük olmalıdır")]
        [Display(Name = "Bakiye")]
        public decimal Bakiye { get; set; }

        [Required(ErrorMessage = "İlçe seçimi zorunludur")]
        [Display(Name = "İlçe")]
        public int IlceId { get; set; }
        
        // İlçe adı (sadece gösterim için)
        [Display(Name = "İlçe")]
        public string IlceAdi { get; set; }

        [Required(ErrorMessage = "Kullanıcı seçimi zorunludur")]
        [Display(Name = "Kullanıcı")]
        //public int KullaniciId { get; set; }
        
        // Dropdown listeler
        public List<SelectListItem> Ilceler { get; set; }
        //public List<SelectListItem> Kullanicilar { get; set; }
    }
} 