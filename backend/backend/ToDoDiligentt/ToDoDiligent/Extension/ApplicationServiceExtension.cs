using Application.Interfaces;
using Hangfire;
using Hangfire.Storage.SQLite;
using Infrastracture.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Persistance;
using System.Collections.Generic;

namespace API.Extension
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
            });

            services.AddDbContext<DataContext>(opt =>
                opt.UseSqlServer(config.GetConnectionString("DefaultConnection"), b => b.MigrationsAssembly("ToDoDiligent")));
                services.AddHangfire(hangfireConfig =>
hangfireConfig.UseSqlServerStorage(config.GetConnectionString("HangfireConnection")));
            services.AddHangfireServer();

            services.AddCors(opt => {
                opt.AddPolicy("CorsPolicy", policy => {
                    policy
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithOrigins("http://localhost:5173")
                        .AllowCredentials(); 
                }); 
            });
            services.AddScoped<IUserAccessor, UserAccessor>();


            return services;
        }
    }
}
