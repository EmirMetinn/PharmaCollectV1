using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.BL;
using PharmaCollectV1.Infrastructure;
using Microsoft.AspNetCore.Identity;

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

            // Identity servislerini ekle
            builder.Services.AddDbContext<PharmaCollectDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<PharmaCollectDbContext>();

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

            app.UseAuthentication(); // Identity için gerekli
            app.UseAuthorization();

            // Alan adı (Area) yapılandırması
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Varsayılan rota
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapRazorPages(); // Razor Pages erişimi için gerekli
            });

            await CreateRolesAsync(app);
            await CreateDemoUserAsync(app);
            await CreateAdminUserAsync(app);
            await app.RunAsync();
        }

        // Roller otomatik oluşturulsun
        private static async Task CreateRolesAsync(IHost appHost)
        {
            using var scope = appHost.Services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roles = { "Admin", "Eczane", "Sürücü" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        // Demo kullanıcı oluştur
        private static async Task CreateDemoUserAsync(IHost appHost)
        {
            using var scope = appHost.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = scope.ServiceProvider.GetRequiredService<PharmaCollectDbContext>();

            var email = "demo@test.com";
            var password = "123456";

            // Kullanıcı var mı kontrol et
            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser == null)
            {
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Sürücü");
                    
                    // Sürücü kaydını güncelle
                    var surucu = await context.Surucu.FirstOrDefaultAsync(s => s.Id == 1);
                    if (surucu != null && surucu.KullaniciId == null)
                    {
                        surucu.KullaniciId = user.Id;
                        await context.SaveChangesAsync();
                    }
                }
            }
        }

        // Admin kullanıcı oluştur
        private static async Task CreateAdminUserAsync(IHost appHost)
        {
            using var scope = appHost.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            var adminEmail = "admin@admin";
            var adminPassword = "Admin123!";

            // Admin kullanıcı var mı kontrol et
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine($"Admin kullanıcı oluşturuldu: {adminEmail} / {adminPassword}");
                }
                else
                {
                    Console.WriteLine("Admin kullanıcı oluşturulamadı:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"- {error.Description}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Admin kullanıcı zaten mevcut.");
            }
        }

    }
}
