using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class KatildigiIhaleViewModel
    {
        public int IhaleId { get; set; }

        [Display(Name = "Ürün Adı")]
        public string UrunAdi { get; set; }

        [Display(Name = "Hedef Miktar")]
        public int HedefMiktar { get; set; }

        [Display(Name = "Piyasa Fiyatı")]
        public decimal PiyasaFiyati { get; set; }

        [Display(Name = "İhale Fiyatı")]
        public decimal UrunIhaleFiyati { get; set; }

        [Display(Name = "Başlangıç Tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Display(Name = "Bitiş Tarihi")]
        public DateTime BitisTarihi { get; set; }

        [Display(Name = "Tedarikçi Adı")]
        public string TedarikciAdi { get; set; }

        [Display(Name = "Katılım Tarihi")]
        public DateTime KatilimTarihi { get; set; }
    }
}
