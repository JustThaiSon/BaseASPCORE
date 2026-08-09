using Microsoft.EntityFrameworkCore;
using System.Reflection;
using FluentValidation.AspNetCore;
using FluentValidation;
using BaseCore.Helpers.ModelHelps;
using BaseCore.Helpers.Utils.Interfaces;
using BaseCore.Helpers.Utils;
using BaseCore.Models.HandleData.Interfaces;
using BaseCore.Models.HandleData;
using BaseCore.Services.WebSockets;
using BaseCore.Models.Mappers;
using BaseCore.Services.Services;
using BaseCore.Services.Services.Interfaces;
using BaseCore.Models.DAOs;
using BaseCore.Models.DAOs.Interfaces;
using BaseCore.Models.Models;
using Microsoft.AspNetCore.Identity;

namespace CmsNekBig.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            var connectionString = configuration.GetConnectionString("Default");

            // Core
            var migrationsAssemblyCore = typeof(BaseCoreContext).GetTypeInfo().Assembly.GetName().Name;
            services.AddDbContext<BaseCoreContext>(builder =>
            {
                builder.UseNpgsql(connectionString, sql => sql.MigrationsAssembly(migrationsAssemblyCore));

                builder.LogTo(Console.WriteLine);
            });

            return services;
        }

        public static IServiceCollection AddServiceContext(this IServiceCollection services, IConfiguration configuration)
        {
            CoreValidationExtensions.Initialize(configuration);
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>();

            services.AddControllersWithViews();
            services.AddAutoMapper(config => config.AddProfile<MapperProfile>());
            services.AddHttpClient();
            //services.AddAuth(jwtSettings);
            services.AddDistributedMemoryCache();

            return services;
        }

        public static IServiceCollection AddCoreService(this IServiceCollection services)
        {
            // AddTransient
            services.AddTransient<ITokenUtils, TokenUtils>();
            services.AddTransient<IDbContext, BaseCoreContext>();



            // AddScoped
            services.AddScoped<WebSocketService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<IProductDao, ProductDao>();
            services.AddTransient<IProductService, ProductService>();
            services.AddScoped<IPasswordHasher<AdminProfile>, PasswordHasher<AdminProfile>>();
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
                Assembly.Load("BaseCore.Models"),
            };

            services.AddValidatorsFromAssemblies(assemblies);
            return services;
        }
    }
}
