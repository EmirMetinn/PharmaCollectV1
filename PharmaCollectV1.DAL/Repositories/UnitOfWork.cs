using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly PharmaCollectDbContext _context;
        public IIhaleKatilimRepository IhaleKatilim { get; }
        public IEczaneRepository Eczane { get; }
        public IIhaleRepository Ihale { get; }
        public IIlRepository Il { get; }
        public IIlceRepository Ilce { get; }
        public ITeslimatRepository Teslimat { get; }
        public IEczaneTalepRepository EczaneTalep { get; }
        public ISatisIlanRepository SatisIlan { get; }
        public IBakiyeIslemRepository BakiyeIslem { get; }
        public IPremiumUyelikRepository PremiumUyelik { get; }
        public ISistemLogRepository SistemLog { get; }
        public IRolRepository Rol { get; }
        public IIhaleIlceRepository IhaleIlce { get; }
        public IOdemeGecmisiRepository OdemeGecmisi { get; }
        public IRepository<Kategori> Kategori { get; }
        public IRepository<Marka> Marka { get; }
        public IRepository<IslemTuru> IslemTuru { get; }
        public IRepository<IPGirisTakibi> IPGirisTakibi { get; }
        public IRepository<YakinIlce> YakinIlce { get; }
        public IRepository<SistemAyar> SistemAyar { get; }
        public IRepository<SurucuBolgeAtama> SurucuBolgeAtama { get; }
        public IRepository<Urun> Urun { get; }
        public IRepository<Tedarikci> Tedarikci { get; }

        public UnitOfWork(
            PharmaCollectDbContext context,
            IEczaneRepository eczane,
            IIhaleRepository ihale,
            IIlRepository il,
            IIlceRepository ilce,
            ITeslimatRepository teslimat,
            IEczaneTalepRepository eczaneTalep,
            ISatisIlanRepository satisIlan,
            IBakiyeIslemRepository bakiyeIslem,
            IPremiumUyelikRepository premiumUyelik,
            ISistemLogRepository sistemLog,
            IRolRepository rol,
            IIhaleIlceRepository ihaleIlce,
            IOdemeGecmisiRepository odemeGecmisi,
            IIhaleKatilimRepository ihaleKatilim,

            IRepository<Kategori> kategori,
            IRepository<Marka> marka,
            IRepository<IslemTuru> islemTuru,
            IRepository<IPGirisTakibi> ipGirisTakibi,
            IRepository<YakinIlce> yakinIlce,
            IRepository<SistemAyar> sistemAyar,
            IRepository<SurucuBolgeAtama> surucuBolgeAtama,
            IRepository<Urun> urun,
            IRepository<Tedarikci> tedarikci)
        {
            _context = context;
            Eczane = eczane;
            Ihale = ihale;
            Il = il;
            Ilce = ilce;
            Teslimat = teslimat;
            EczaneTalep = eczaneTalep;
            SatisIlan = satisIlan;
            BakiyeIslem = bakiyeIslem;
            PremiumUyelik = premiumUyelik;
            SistemLog = sistemLog;
            Rol = rol;
            IhaleIlce = ihaleIlce;
            OdemeGecmisi = odemeGecmisi;
            Kategori = kategori;
            Marka = marka;
            IslemTuru = islemTuru;
            IPGirisTakibi = ipGirisTakibi;
            YakinIlce = yakinIlce;
            SistemAyar = sistemAyar;
            SurucuBolgeAtama = surucuBolgeAtama;
            Urun = urun;
            Tedarikci = tedarikci;
            IhaleKatilim = ihaleKatilim;
        }

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();
    }
}