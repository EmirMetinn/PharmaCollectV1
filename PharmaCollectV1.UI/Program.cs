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
using PharmaCollectV1.UI.Middleware;
using PharmaCollectV1.BL.Validators;
using PharmaCollectV1.Infrastructure.Services;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;

namespace PharmaCollectV1.UI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            // Katman servislerini kaydet
            builder.Services.AddSignalR(); // ✅ SIGNALR

            // Identity ve Authentication
            builder.Services.AddAuthentication("Cookies")
                .AddCookie("Cookies", options =>
                {
                    options.LoginPath = "/Login";
                    options.LogoutPath = "/Login/Logout";
                    options.AccessDeniedPath = "/Login";
                    options.ExpireTimeSpan = TimeSpan.FromHours(24);
                    options.SlidingExpiration = true;
                });

            builder.Services.AddAuthorization();

            // Session desteği ekle
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // API Controllers ve Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { 
                    Title = "PharmaCollect API", 
                    Version = "v1",
                    Description = "PharmaCollect İlaç Toplama Platformu API",
                    Contact = new() { Name = "PharmaCollect Team", Email = "api@pharmacollect.com" }
                });
                
                // XML comments için
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }
            });

            // FluentValidation
            builder.Services.AddFluentValidation(fv => 
            {
                fv.RegisterValidatorsFromAssemblyContaining<EczaneValidator>();
                fv.DisableDataAnnotationsValidation = false;
            });

            // Cache Services
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<ICacheService, MemoryCacheService>();
            
            // Script Manager Service
            builder.Services.AddScoped<PharmaCollectV1.UI.Services.IScriptManagerService, PharmaCollectV1.UI.Services.ScriptManagerService>();

            // Payment Service
            builder.Services.AddHttpClient<IPaymentService, PaymentService>();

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

            // Global Exception Handling
            app.UseGlobalExceptionHandling();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                // Development ortamında Swagger'ı etkinleştir
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PharmaCollect API V1");
                    c.RoutePrefix = "api-docs";
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication(); // Identity için gerekli
            
            // Session middleware'ini ekle
            app.UseSession();
            
            // Authentication ve Authorization sıralaması
            app.UseAuthentication();
            app.UseAuthorization();

            // Alan adı (Area) yapılandırması
            
            // Test middleware (geliştirme amaçlı)
            if (app.Environment.IsDevelopment())
            {
                app.UseTestMiddleware();
            }
            
            // Role-based authorization middleware (Authentication'dan sonra)
            app.UseRoleBasedAuthorization();

            // API Routes
            app.MapControllers();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
      name: "areas",
      pattern: "{area:exists}/{controller=AnaSayfa}/{action=Index}/{id?}");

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
            // ✅ SignalR Hub route
            app.MapHub<PharmaCollectV1.UI.Hubs.BildirimHub>("/bildirimHub");

            app.Run();
        }

    }
}
