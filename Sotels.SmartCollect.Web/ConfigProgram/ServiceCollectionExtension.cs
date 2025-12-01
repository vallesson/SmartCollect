using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Models;
using System.Text;

namespace Sotels.SmartCollect.Web.ConfigProgram
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddAppsttingsReferences(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SmatCollectIdentityDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("CollectorConnection")));


            services.AddIdentity<SmartCollectUserIdentity, IdentityRole>(
               options =>
               {
                   options.SignIn.RequireConfirmedAccount = false;
                   options.Password.RequireDigit = false;
                   options.Password.RequireLowercase = false;
                   options.Password.RequireNonAlphanumeric = false;
                   //options.Password.RequiredLength = 8;
                   options.Password.RequireUppercase = false;
               }
               ).AddEntityFrameworkStores<SmatCollectIdentityDbContext>()
               .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "SmartCollect";
                options.ExpireTimeSpan = new TimeSpan(1, 0, 0);
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                options.SlidingExpiration = true;
            });

            //// configure strongly typed settings objects for Jwt
            var jwtSection = configuration.GetSection("JwtBearerTokenSettings");
            services.Configure<JwtBearerTokenSettings>(jwtSection);
            var jwtBearerTokenSettings = jwtSection.Get<JwtBearerTokenSettings>();
            var key = Encoding.ASCII.GetBytes(jwtBearerTokenSettings.SecretKey);

            services.AddAuthentication()
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidIssuer = jwtBearerTokenSettings.Issuer,
                    ValidAudience = jwtBearerTokenSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                };
            });

            //Cors policy
            services.AddCors(options =>
            {
                options.AddPolicy("DevCorsPolicy", builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(options =>
                    {
                        options.LoginPath = "/Identity/Account/Login";
                    });
            return services;
        }
    
    }
}
