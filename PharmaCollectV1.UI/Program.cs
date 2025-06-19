using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.Services;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.BL;
using PharmaCollectV1.Infrastructure;
using PharmaCollectV1.UI.Middleware;
using PharmaCollectV1.BL.Validators;
using PharmaCollectV1.Infrastructure.Services;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;

namespace PharmaCollectV1.UI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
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
            
            // Session middleware'ini ekle
            app.UseSession();
            
            // Authentication ve Authorization sıralaması
            app.UseAuthentication();
            app.UseAuthorization();
            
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
      pattern: "{area:exists}/{controller=AnaSayfa}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // ✅ SignalR Hub route
            app.MapHub<PharmaCollectV1.UI.Hubs.BildirimHub>("/bildirimHub");

            app.Run();
        }
    }
}
