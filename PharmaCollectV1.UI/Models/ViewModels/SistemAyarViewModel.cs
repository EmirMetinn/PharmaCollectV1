using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class SistemAyarViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Anahtar zorunludur")]
        [Display(Name = "Anahtar")]
        public string Anahtar { get; set; }

        [Required(ErrorMessage = "Değer zorunludur")]
        [Display(Name = "Değer")]
        public string Deger { get; set; }

        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }
    }
} 