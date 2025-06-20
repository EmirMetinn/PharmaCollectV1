using System;
using System.Collections.Generic;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.BL.DTOs
{
    public class IhaleDTO
    {
        public int Id { get; set; }
        public int HedefMiktar { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime KapanisTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public decimal UrunIhaleFiyati { get; set; }
        public decimal PiyasaFiyati { get; set; }
        public int MinimumKatilim { get; set; }
        public int MaksimumMiktar { get; set; }
        public IhaleDurum Durum { get; set; }
        public int BekleyenTeslimatSayisi { get; set; }
        
        // Foreign Keys
        public int UrunId { get; set; }
        public int TedarikciId { get; set; }
        
        // Navigation Properties (sadece isimler)
        public string UrunAdi { get; set; }
        public string TedarikciAdi { get; set; }
        public List<string> KatilimciEczaneler { get; set; }
        public List<string> IhaleIlceler { get; set; }
    }
} 