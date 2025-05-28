using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class RolViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı rolü zorunludur")]
        [Display(Name = "Kullanıcı Rolü")]
        public string KullaniciRolu { get; set; }
        
        public int KullaniciSayisi { get; set; }
    }
} 