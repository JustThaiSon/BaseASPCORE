using Microsoft.EntityFrameworkCore;
using System.Reflection;
using FluentValidation.AspNetCore;
using FluentValidation;
using HailouAICore.Helpers.ModelHelps;
using HailouAICore.Helpers.Utils.Interfaces;
using HailouAICore.Helpers.Utils;
using HailouAICore.Models.HandleData.Interfaces;
using HailouAICore.Models.HandleData;
using HailouAICore.Services.WebSockets;
using HailouAICore.Models.Mappers;
using HailouAICore.Services.Services;
using HailouAICore.Services.Services.Interfaces;

namespace CmsNekBig.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            var connectionString = configuration.GetConnectionString("Default");

            // Core
            var migrationsAssemblyCore = typeof(HailouAICoreContext).GetTypeInfo().Assembly.GetName().Name;
            services.AddDbContext<HailouAICoreContext>(builder =>
            {
                builder.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(migrationsAssemblyCore));

                builder.LogTo(Console.WriteLine);
            });

            return services;
        }

        public static IServiceCollection AddServiceContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>();

            services.AddControllersWithViews();
            services.AddAutoMapper(typeof(MapperProfile));
            services.AddHttpClient();
            //services.AddAuth(jwtSettings);
            services.AddDistributedMemoryCache();

            return services;
        }

        public static IServiceCollection AddCoreService(this IServiceCollection services)
        {
            // AddTransient
            services.AddTransient<ITokenUtils, TokenUtils>();
            services.AddTransient<IDbContext, HailouAICoreContext>();



            // AddScoped
            services.AddScoped<WebSocketService>();
            services.AddScoped<ICallApiUtils, CallApiUtil>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSession(options => {
                options.IdleTimeout = TimeSpan.FromDays(8);
            });

            // AddSingleton
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IRedisService, RedisService>();
            var serviceProvider = services.BuildServiceProvider();
            var httpContextAccessor = serviceProvider.GetService<IHttpContextAccessor>();
            HttpContextHelper.Configure(httpContextAccessor);
            services.AddSingleton<IWebSocketManager, WebSocketManager>();

            return services;
        }

        public static IServiceCollection AddCORS(this IServiceCollection services, string name)
        {
            // CORS
            services.AddCors(builder =>
            {
                builder.AddPolicy(
                    name: name,
                    policy =>
                    {
                        policy.AllowAnyHeader();
                        policy.AllowAnyMethod();
                        policy.AllowAnyOrigin();
                    }
                    );
            });

            return services;
        }

        public static IServiceCollection AddCoreExtention(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation()
                .AddFluentValidationClientsideAdapters();

            var assemblies = new List<Assembly>
            {
                Assembly.GetExecutingAssembly(),
                Assembly.Load("HailouAICore.Models"),
            };

            services.AddValidatorsFromAssemblies(assemblies);
            return services;
        }
    }
}
