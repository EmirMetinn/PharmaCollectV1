using System;
using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class Bildirim : BaseEntity
    {
        public int Id { get; set; }
        public int EczaneId { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime Tarih { get; set; }
        public bool OkunduMu { get; set; }

        // Navigation property (opsiyonel ama önerilir)
        public Eczane Eczane { get; set; }
    }
}
