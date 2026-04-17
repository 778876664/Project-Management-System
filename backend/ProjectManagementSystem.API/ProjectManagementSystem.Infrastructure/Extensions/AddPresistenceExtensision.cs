using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Internal;
using System.Globalization;

namespace ProjectManagementSystem.Infrastructure.Extensions
{
    public static class AddPresistenceExtensision
    {
        public static IServiceCollection AddPresistence(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<DbContexts.ApplicationDbContext>(op =>
            {
                op.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                op.EnableSensitiveDataLogging();
            }
            );



            services.AddLocalization(options => options.ResourcesPath = "Resources");
            services.AddHttpContextAccessor();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });




            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new List<CultureInfo>
            {
                new CultureInfo("ar-SA"),
                new CultureInfo("en-US"),

            };

                var cookieProvider = new CookieRequestCultureProvider
                {
                    CookieName = "culture"
                };

                options.DefaultRequestCulture = new RequestCulture("ar-SA", "ar-SA");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
                options.RequestCultureProviders.Insert(0, cookieProvider);


            });


            services.TryAddSingleton<ISystemClock, SystemClock>();
            return services;
        }
    }
}
