using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Context
{
    internal class PharmaCollectDbContext : DbContext
    {
        public PharmaCollectDbContext(DbContextOptions<PharmaCollectDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanici { get; set; }
        public DbSet<Eczane> Eczane { get; set; }
        public DbSet<Surucu> Surucu { get; set; }
        public DbSet<Tedarikci> Tedarikci { get; set; }
        public DbSet<PremiumUyelik> PremiumUyelik { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<Il> Il { get; set; }
        public DbSet<Ilce> Ilce { get; set; }
        public DbSet<YakinIlce> YakinIlce { get; set; }
        public DbSet<SurucuBolgeAtama> SurucuBolgeAtama { get; set; }
        public DbSet<Urun> Urun { get; set; }
        public DbSet<Marka> Marka { get; set; }
        public DbSet<Kategori> Kategori { get; set; }
        public DbSet<Ihale> Ihale { get; set; }
        public DbSet<IhaleKatilim> IhaleKatilim { get; set; }
        public DbSet<EczaneTalep> EczaneTalep { get; set; }
        public DbSet<IhaleIlce> IhaleIlce{ get; set; }
        public DbSet<Teslimat> Teslimat { get; set; }
        public DbSet<IPGirisTakibi> IPGirisTakibi { get; set; }
        public DbSet<OdemeGecmisi> OdemeGecmisi { get; set; }
        public DbSet<SatisIlan> SatisIlan { get; set; }
        public DbSet<SistemLog> SistemLog { get; set; }
        public DbSet<SistemAyar> SistemAyar { get; set; }
        public DbSet<BakiyeIslem> BakiyeIslem { get; set; }
        public DbSet<IslemTuru> IslemTuru{ get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // İlişki ve konfigürasyonlar burada yapılabilir.
            modelBuilder.Entity<Teslimat>()
            .HasOne(t => t.Surucu)
            .WithMany(s => s.Teslimatlar)
            .HasForeignKey(t => t.SurucuId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}