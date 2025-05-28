using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.MappingProfiles;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.UI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            // Service Layer
            builder.Services.AddScoped<IEczaneService, EczaneService>();
            builder.Services.AddScoped<IIhaleService, IhaleService>();
            builder.Services.AddScoped<IIlService, IlService>();
            builder.Services.AddScoped<IIlceService, IlceService>();
            builder.Services.AddScoped<ITeslimatService, TeslimatService>();
            builder.Services.AddScoped<IEczaneTalepService, EczaneTalepService>();
            builder.Services.AddScoped<ISatisIlanService, SatisIlanService>();
            builder.Services.AddScoped<IBakiyeIslemService, BakiyeIslemService>();
            builder.Services.AddScoped<IPremiumUyelikService, PremiumUyelikService>();
            builder.Services.AddScoped<ISistemLogService, SistemLogService>();
            builder.Services.AddScoped<IRolService, RolService>();
            builder.Services.AddScoped<IIhaleIlceService, IhaleIlceService>();
            builder.Services.AddScoped<IOdemeGecmisiService, OdemeGecmisiService>();
            builder.Services.AddScoped<IKullaniciService, KullaniciService>();
            builder.Services.AddScoped<ISurucuService, SurucuService>();
            builder.Services.AddScoped<IIhaleKatilimService, IhaleKatilimService>();
            builder.Services.AddScoped<IKategoriService, KategoriService>();
            builder.Services.AddScoped<IMarkaService, MarkaService>();
            builder.Services.AddScoped<IIslemTuruService, IslemTuruService>();
            builder.Services.AddScoped<IYakinIlceService, YakinIlceService>();
            builder.Services.AddScoped<ISistemAyarService, SistemAyarService>();
            builder.Services.AddScoped<ISurucuBolgeAtamaService, SurucuBolgeAtamaService>();
            builder.Services.AddScoped<ITedarikciService, TedarikciService>();
            builder.Services.AddScoped<ISistemLogService, SistemLogService>();
            builder.Services.AddScoped<IIPGirisTakibiService, IPGirisTakibiService>();
            
            // Özel Repository'ler
            builder.Services.AddScoped<IEczaneRepository, EczaneRepository>();
            builder.Services.AddScoped<IIhaleRepository, IhaleRepository>();
            builder.Services.AddScoped<IIlRepository, IlRepository>();
            builder.Services.AddScoped<IIlceRepository, IlceRepository>();
            builder.Services.AddScoped<ITeslimatRepository, TeslimatRepository>();
            builder.Services.AddScoped<IEczaneTalepRepository, EczaneTalepRepository>();
            builder.Services.AddScoped<ISatisIlanRepository, SatisIlanRepository>();
            builder.Services.AddScoped<IBakiyeIslemRepository, BakiyeIslemRepository>();
            builder.Services.AddScoped<IPremiumUyelikRepository, PremiumUyelikRepository>();
            builder.Services.AddScoped<ISistemLogRepository, SistemLogRepository>();
            builder.Services.AddScoped<IRolRepository, RolRepository>();
            builder.Services.AddScoped<IIhaleIlceRepository, IhaleIlceRepository>();
            builder.Services.AddScoped<IOdemeGecmisiRepository, OdemeGecmisiRepository>();
            builder.Services.AddScoped<IKullaniciRepository, KullaniciRepository>();
            builder.Services.AddScoped<ISurucuRepository, SurucuRepository>();
            builder.Services.AddScoped<IIhaleKatilimRepository, IhaleKatilimRepository>();

            // Generic Repository'ler
            builder.Services.AddScoped<IRepository<Kategori>, GenericRepository<Kategori>>();
            builder.Services.AddScoped<IRepository<Marka>, GenericRepository<Marka>>();
            builder.Services.AddScoped<IRepository<IslemTuru>, GenericRepository<IslemTuru>>();
            builder.Services.AddScoped<IRepository<IPGirisTakibi>, GenericRepository<IPGirisTakibi>>();
            builder.Services.AddScoped<IRepository<YakinIlce>, GenericRepository<YakinIlce>>();
            builder.Services.AddScoped<IRepository<SistemAyar>, GenericRepository<SistemAyar>>();
            builder.Services.AddScoped<IRepository<SurucuBolgeAtama>, GenericRepository<SurucuBolgeAtama>>();
            builder.Services.AddScoped<IRepository<Urun>, GenericRepository<Urun>>();
            builder.Services.AddScoped<IRepository<Tedarikci>, GenericRepository<Tedarikci>>();
            
            builder.Services.AddAutoMapper(typeof(EczaneProfile));

            // Add DbContext with environment-based connection string
            builder.Services.AddDbContext<PharmaCollectDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
