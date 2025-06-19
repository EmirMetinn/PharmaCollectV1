using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class AdminBildirimViewModel
    {
        [Required(ErrorMessage = "Başlık zorunludur")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
        [Display(Name = "Bildirim Başlığı")]
        public string Baslik { get; set; }

        [Required(ErrorMessage = "İçerik zorunludur")]
        [StringLength(1000, ErrorMessage = "İçerik en fazla 1000 karakter olabilir")]
        [Display(Name = "Bildirim İçeriği")]
        public string Icerik { get; set; }

        [Display(Name = "Tüm Eczanelere Gönder")]
        public bool TumEczaneler { get; set; }

        [Display(Name = "Eczane Seçiniz")]
        public int? SeciliEczaneId { get; set; }

        public List<SelectListItem> Eczaneler { get; set; } = new List<SelectListItem>();
    }
} 