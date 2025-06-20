using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PharmaCollectV1.Core.Interfaces.Services;
using PharmaCollectV1.Infrastructure.Services;

namespace PharmaCollectV1.Infrastructure
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // HTTP Client'ları kaydet
            services.AddHttpClient<IGeminiAIService, GeminiAIService>();

            // External Services
            services.AddScoped<IGeminiAIService, GeminiAIService>();
            services.AddTransient<IEmailSender, EmailSender>();

            return services;
        }
    }
} 