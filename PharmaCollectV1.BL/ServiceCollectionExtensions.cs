using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
// BL servis ve interface'leri
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.Services;
// DAL repository ve interface'leri
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using AutoMapper;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace PharmaCollectV1.BL
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services, IConfiguration configuration)
        {
            // Service Layer
            services.AddScoped<IEczaneService, EczaneService>(provider =>
            {
                var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
                var mapper = provider.GetRequiredService<IMapper>();
                var emailSender = provider.GetRequiredService<IEmailSender>();
                var userManager = provider.GetRequiredService<UserManager<IdentityUser>>();
                return new EczaneService(unitOfWork, mapper, emailSender, userManager);
            });
            services.AddScoped<IIhaleService, IhaleService>();
            services.AddScoped<IIlService, IlService>();
            services.AddScoped<IIlceService, IlceService>();
            services.AddScoped<ITeslimatService, TeslimatService>();
            services.AddScoped<IEczaneTalepService, EczaneTalepService>();
            services.AddScoped<ISatisIlanService, SatisIlanService>();
            services.AddScoped<IBakiyeIslemService, BakiyeIslemService>();
            services.AddScoped<IPremiumUyelikService, PremiumUyelikService>();
            services.AddScoped<ISistemLogService, SistemLogService>();
            services.AddScoped<IIhaleIlceService, IhaleIlceService>();
            services.AddScoped<IOdemeGecmisiService, OdemeGecmisiService>();
            services.AddScoped<ISurucuService, SurucuService>(provider =>
            {
                var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
                var mapper = provider.GetRequiredService<IMapper>();
                var userManager = provider.GetRequiredService<UserManager<IdentityUser>>();
                return new SurucuService(unitOfWork, mapper, userManager);
            });
            services.AddScoped<IIhaleKatilimService, IhaleKatilimService>();
            services.AddScoped<IKategoriService, KategoriService>();
            services.AddScoped<IMarkaService, MarkaService>();
            services.AddScoped<IUrunService, UrunService>();
            services.AddScoped<IIslemTuruService, IslemTuruService>();
            services.AddScoped<IYakinIlceService, YakinIlceService>();
            services.AddScoped<ISistemAyarService, SistemAyarService>();
            services.AddScoped<ISurucuBolgeAtamaService, SurucuBolgeAtamaService>();
            services.AddScoped<ITedarikciService, TedarikciService>();
            services.AddScoped<IIPGirisTakibiService, IPGirisTakibiService>();
            services.AddScoped<IBildirimService, BildirimService>();
            services.AddScoped<IUrunService, UrunService>(); // ✅ Eksik servis eklendi
            
            // Gemini AI ve Rota Optimizasyon Servisleri
            services.AddScoped<RotaOptimizasyonService>();

            // Repository Layer
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEczaneRepository, EczaneRepository>();
            services.AddScoped<IIhaleRepository, IhaleRepository>();
            services.AddScoped<IIlRepository, IlRepository>();
            services.AddScoped<IIlceRepository, IlceRepository>();
            services.AddScoped<ITeslimatRepository, TeslimatRepository>();
            services.AddScoped<IEczaneTalepRepository, EczaneTalepRepository>();
            services.AddScoped<ISatisIlanRepository, SatisIlanRepository>();
            services.AddScoped<IBakiyeIslemRepository, BakiyeIslemRepository>();
            services.AddScoped<IPremiumUyelikRepository, PremiumUyelikRepository>();
            services.AddScoped<ISistemLogRepository, SistemLogRepository>();
            services.AddScoped<IIhaleIlceRepository, IhaleIlceRepository>();
            services.AddScoped<IOdemeGecmisiRepository, OdemeGecmisiRepository>();
            services.AddScoped<ISurucuRepository, SurucuRepository>();
            services.AddScoped<IIhaleKatilimRepository, IhaleKatilimRepository>();
            services.AddScoped<ITedarikciRepository, TedarikciRepository>();
            services.AddScoped<IIPGirisTakibiRepository, IPGirisTakibiRepository>();
            services.AddScoped<IKategoriRepository, KategoriRepository>();
            services.AddScoped<IMarkaRepository, MarkaRepository>();
            services.AddScoped<IIslemTuruRepository, IslemTuruRepository>();
            services.AddScoped<IYakinIlceRepository, YakinIlceRepository>();
            services.AddScoped<ISistemAyarRepository, SistemAyarRepoistory>();
            services.AddScoped<ISurucuBolgeAtamaRepository, SurucuBolgeAtamaRepository>();
            services.AddScoped<IIhaleIlceRepository, IhaleIlceRepository>();
            services.AddScoped<IUrunRepository, UrunRepository>();

            // Generic Repository'ler
            services.AddScoped<IRepository<Kategori>, GenericRepository<Kategori>>();
            services.AddScoped<IRepository<Marka>, GenericRepository<Marka>>();
            services.AddScoped<IRepository<IslemTuru>, GenericRepository<IslemTuru>>();
            services.AddScoped<IRepository<IPGirisTakibi>, GenericRepository<IPGirisTakibi>>();
            services.AddScoped<IRepository<YakinIlce>, GenericRepository<YakinIlce>>();
            services.AddScoped<IRepository<SistemAyar>, GenericRepository<SistemAyar>>();
            services.AddScoped<IRepository<SurucuBolgeAtama>, GenericRepository<SurucuBolgeAtama>>();
            services.AddScoped<IRepository<Urun>, GenericRepository<Urun>>();
            services.AddScoped<IRepository<Tedarikci>, GenericRepository<Tedarikci>>();
            services.AddScoped<IRepository<Bildirim>, GenericRepository<Bildirim>>();

            // DbContext
            services.AddDbContext<PharmaCollectDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


            return services;
        }
    }
} 