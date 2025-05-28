using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    internal class IslemTuruViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İşlem adı zorunludur")]
        [Display(Name = "İşlem Adı")]
        public string IslemAdi { get; set; }
    }
} 