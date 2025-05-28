using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class KullaniciViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-posta")]
        public string EPosta { get; set; }

        [Required(ErrorMessage = "Rol seçimi zorunludur")]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        // Navigation Property
        public RolViewModel Rol { get; set; }

        // Collection Navigation Properties
        public List<EczaneViewModel> Eczaneler { get; set; }
        public List<SurucuViewModel> Suruculer { get; set; }
    }
}