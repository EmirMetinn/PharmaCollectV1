using System;
using System.Threading.Tasks;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IUnitOfWork : IDisposable
    {
        IIhaleKatilimRepository IhaleKatilim { get; }  
        IEczaneRepository Eczane { get; }
        IIhaleRepository Ihale { get; }
        IIlRepository Il { get; }
        IIlceRepository Ilce { get; }
        ITeslimatRepository Teslimat { get; }
        IEczaneTalepRepository EczaneTalep { get; }
        ISatisIlanRepository SatisIlan { get; }
        IBakiyeIslemRepository BakiyeIslem { get; }
        IPremiumUyelikRepository PremiumUyelik { get; }
        ISistemLogRepository SistemLog { get; }
        IRolRepository Rol { get; }
        IIhaleIlceRepository IhaleIlce { get; }
        IOdemeGecmisiRepository OdemeGecmisi { get; }
        IRepository<Kategori> Kategori { get; }
        IRepository<Marka> Marka { get; }
        IRepository<IslemTuru> IslemTuru { get; }
        IRepository<IPGirisTakibi> IPGirisTakibi { get; }
        IRepository<YakinIlce> YakinIlce { get; }
        IRepository<SistemAyar> SistemAyar { get; }
        IRepository<SurucuBolgeAtama> SurucuBolgeAtama { get; }
        IRepository<Urun> Urun { get; }
        IRepository<Tedarikci> Tedarikci { get; }
        
        Task<int> SaveAsync();
    }
}


