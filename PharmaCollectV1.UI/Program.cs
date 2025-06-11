using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.BL;
using PharmaCollectV1.Infrastructure;

namespace PharmaCollectV1.UI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Servis kayıtları
            builder.Services.AddControllersWithViews();

            // Katman servislerini kaydet
            builder.Services.AddBusinessLayer(builder.Configuration);
            builder.Services.AddInfrastructureServices(builder.Configuration);

            var app = builder.Build();

            // Hata yönetimi
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Alan adı (Area) yapılandırması
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Varsayılan rota
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
