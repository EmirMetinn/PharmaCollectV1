using Microsoft.AspNetCore.Authorization;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.UI.Middleware
{
    public class RoleBasedAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RoleBasedAuthorizationMiddleware> _logger;

        public RoleBasedAuthorizationMiddleware(RequestDelegate next, ILogger<RoleBasedAuthorizationMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                var path = context.Request.Path.Value?.ToLower();
                _logger.LogDebug("Processing request for path: {Path}", path);
                
                // Login sayfası ve static dosyalar için kontrol atla
                if (IsExcludedPath(path))
                {
                    _logger.LogDebug("Path {Path} is excluded from authorization", path);
                    await _next(context);
                    return;
                }
                
                await ProcessAuthorizationAsync(context, path);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RoleBasedAuthorizationMiddleware");
                throw;
            }
        }

        private static bool IsExcludedPath(string? path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            
            var excludedPaths = new[]
            {
                "/login", "/home", "/basvuru", "/css", "/js", 
                "/images", "/lib", "/assets", "/api-docs", "/swagger"
            };
            
            return excludedPaths.Any(excludedPath => path.Contains(excludedPath));
        }

        private async Task ProcessAuthorizationAsync(HttpContext context, string? path)
        {
            
            // Admin area kontrolü
            if (path?.StartsWith("/admin") == true)
            {
                if (!context.User.Identity.IsAuthenticated)
                {
                    _logger.LogWarning("Unauthenticated user trying to access admin area");
                    context.Response.Redirect("/Login");
                    return;
                }
                
                if (!context.User.IsInRole(UserRoles.Admin))
                {
                    _logger.LogWarning("User {User} trying to access admin area without proper role", 
                        context.User.Identity.Name);
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Bu alana erişim yetkiniz bulunmamaktadır.");
                    return;
                }
            }
            
            // Eczane area kontrolü
            if (path?.StartsWith("/eczane") == true)
            {
                if (!context.User.Identity.IsAuthenticated)
                {
                    _logger.LogWarning("Unauthenticated user trying to access eczane area");
                    context.Response.Redirect("/Login");
                    return;
                }
                
                if (!context.User.IsInRole(UserRoles.Eczane) && !context.User.IsInRole(UserRoles.Admin))
                {
                    _logger.LogWarning("User {User} trying to access eczane area without proper role", 
                        context.User.Identity.Name);
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Bu alana erişim yetkiniz bulunmamaktadır.");
                    return;
                }
            }

            // Surucu area kontrolü
            if (path?.StartsWith("/surucu") == true)
            {
                if (!context.User.Identity.IsAuthenticated)
                {
                    _logger.LogWarning("Unauthenticated user trying to access surucu area");
                    context.Response.Redirect("/Login");
                    return;
                }
                
                if (!context.User.IsInRole(UserRoles.Surucu) && !context.User.IsInRole(UserRoles.Admin))
                {
                    _logger.LogWarning("User {User} trying to access surucu area without proper role", 
                        context.User.Identity.Name);
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Bu alana erişim yetkiniz bulunmamaktadır.");
                    return;
                }
            }

            _logger.LogDebug("Authorization passed for path: {Path}", path);
            await _next(context);
        }
    }

    public static class RoleBasedAuthorizationMiddlewareExtensions
    {
        public static IApplicationBuilder UseRoleBasedAuthorization(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RoleBasedAuthorizationMiddleware>();
        }
    }
} 