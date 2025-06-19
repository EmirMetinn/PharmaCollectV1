using System;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.BL.DTOs
{
    public class TeslimatDTO
    {
        public int Id { get; set; }
        public bool TeslimEdildiMi { get; set; }
        public DateTime TeslimatTarihi { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
        public TeslimatDurum Durum { get; set; }
        
        // Foreign Keys
        public int IhaleKatilimId { get; set; }
        public int SurucuId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; }
        public string EczaneAdres { get; set; }
        public string EczaneTelefon { get; set; }
        public int IhaleId { get; set; }
        public int SiraNo { get; set; }
        public string SurucuAdSoyad { get; set; }
        public EczaneDTO Eczane { get; set; }
        
        // Yeni özellikler - Eczane teslimat listesi için
        public string UrunAdi { get; set; }
        public int TalepMiktar { get; set; }
        public string TeslimatDurumu 
        { 
            get 
            {
                return Durum switch
                {
                    TeslimatDurum.Hazirlaniyor => "Bekleniyor",
                    TeslimatDurum.Yolda => "Yolda",
                    TeslimatDurum.TeslimEdildi => "Teslim Edildi",
                    TeslimatDurum.Iptal => "İptal",
                    _ => "Bilinmiyor"
                };
            }
        }
        public DateTime TahminiTeslimatTarihi { get; set; }
        public string TeslimatAdresi { get; set; }
    }
} 